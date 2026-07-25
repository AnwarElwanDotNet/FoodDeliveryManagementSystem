const CartService = {

    key: "cart",

    getCart() {
        try {
            // ✅ لو في علامة مسح، ارجع []
            if (sessionStorage.getItem('forceClearCart') === 'true') {
                localStorage.removeItem(this.key);
                return [];
            }
            const data = localStorage.getItem(this.key);
            return data ? JSON.parse(data) : [];
        } catch {
            return [];
        }
    },

    save(cart) {
        // ✅ لو في علامة مسح، متخزنش
        if (sessionStorage.getItem('forceClearCart') === 'true') {
            localStorage.removeItem(this.key);
            return;
        }
        localStorage.setItem(this.key, JSON.stringify(cart));
        this.updateBadge();
    },

    clear() {
        localStorage.removeItem(this.key);
        sessionStorage.removeItem(this.key);
        sessionStorage.removeItem('cartCleared');
        sessionStorage.removeItem('orderConfirmed');
        sessionStorage.removeItem('pendingOrderId');
        sessionStorage.removeItem('pendingOrderTotal');
        this.updateBadge();
        console.log("🗑️ Cart cleared");
    },

    updateBadge() {
        const count = this.count();
        const badge = document.getElementById('cartBadge');
        if (badge) badge.textContent = count;
    },

    add(item) {
        // ✅ لو في علامة مسح، متضيفش
        if (sessionStorage.getItem('forceClearCart') === 'true') {
            return { success: false, message: "Cart is being cleared" };
        }

        if (!item?.id || !item?.restaurantId) {
            return { success: false, message: "Invalid item" };
        }

        const cart = this.getCart();

        if (cart.length > 0 && cart[0].restaurantId !== item.restaurantId) {
            return { success: false, message: "Only one restaurant allowed" };
        }

        const existing = cart.find(x => x.id === item.id);

        if (existing) {
            existing.quantity += item.quantity || 1;
        } else {
            cart.push({
                id: item.id,
                name: item.name,
                price: item.price,
                quantity: item.quantity || 1,
                restaurantId: item.restaurantId,
                options: item.options || []
            });
        }

        this.save(cart);
        this.updateBadge();
        return { success: true };
    },

    addItem(item) {
        return this.add(item);
    },

    remove(id) {
        let cart = this.getCart();
        cart = cart.filter(x => x.id !== id);
        this.save(cart);
        this.updateBadge();
    },

    updateQty(id, qty) {
        if (qty < 1) {
            this.remove(id);
            return;
        }

        const cart = this.getCart();
        const item = cart.find(x => x.id === id);
        if (!item) return;

        item.quantity = qty;
        this.save(cart);
        this.updateBadge();
    },

    getTotal() {
        return this.getCart().reduce((sum, i) => sum + (i.price * i.quantity), 0);
    },

    count() {
        return this.getCart().reduce((sum, i) => sum + i.quantity, 0);
    },

    async saveCartToBackend() {
        const cart = this.getCart();

        if (cart.length === 0) {
            throw new Error("Cart is empty");
        }

        const restaurantId = cart[0].restaurantId;

        const items = cart.map(item => ({
            menuItemId: item.id,
            quantity: item.quantity,
            optionIds: item.options?.map(o => o.id) || []
        }));

        const payload = {
            restaurantId: restaurantId,
            items: items
        };

        console.log("🔄 Saving cart to backend:", payload);

        return new Promise((resolve, reject) => {
            ApiClient.post(
                CONSTANTS.API.CART.BASE + "/SaveCart",
                payload,
                (data) => {
                    console.log("✅ Cart saved successfully:", data);
                    resolve(data);
                },
                (error) => {
                    console.error("❌ Failed to save cart:", error);
                    reject(error);
                }
            );
        });
    }
};