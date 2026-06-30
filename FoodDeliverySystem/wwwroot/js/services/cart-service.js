const CartService = {

    key: "cart",

    getCart() {
        return JSON.parse(localStorage.getItem(this.key) || "[]");
    },

    save(cart) {
        localStorage.setItem(this.key, JSON.stringify(cart));
    },

    clear() {
        localStorage.removeItem(this.key);
    },

    add(item) {

        if (!item?.id || !item?.restaurantId) {
            return { success: false, message: "Invalid item" };
        }

        const cart = this.getCart();

        if (cart.length > 0 &&
            cart[0].restaurantId !== item.restaurantId) {
            return {
                success: false,
                message: "Only one restaurant allowed"
            };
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

        return { success: true };
    },

    // ✅ FIX: compatibility with old UI
    addItem(item) {
        return this.add(item);
    },

    remove(id) {
        let cart = this.getCart();
        cart = cart.filter(x => x.id !== id);
        this.save(cart);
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
    },

    getTotal() {
        return this.getCart().reduce(
            (sum, i) => sum + (i.price * i.quantity),
            0
        );
    },

    count() {
        return this.getCart()
            .reduce((sum, i) => sum + i.quantity, 0);
    }
};