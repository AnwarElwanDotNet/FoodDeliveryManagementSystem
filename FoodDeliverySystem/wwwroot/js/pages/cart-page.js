const CartPage = {

    init() {
        this.render();
        this.bindEvents();
    },

    bindEvents() {

        document.addEventListener("click", (e) => {

            const id = e.target.dataset.id;

            if (!id) return;

            if (e.target.classList.contains("minus")) {
                this.changeQty(id, -1);
            }

            if (e.target.classList.contains("plus")) {
                this.changeQty(id, +1);
            }

            if (e.target.classList.contains("remove")) {
                CartService.remove(id);
                this.render();
            }
        });

        document.getElementById("checkoutBtn")
            ?.addEventListener("click", () => this.checkout());
    },

    render() {

        const container = document.getElementById("cartContainer");
        const total = document.getElementById("cartTotal");

        const cart = CartService.getCart();

        if (!container) return;

        if (cart.length === 0) {
            container.innerHTML = "<p>Cart is empty</p>";
            total.innerText = "0 EGP";
            return;
        }

        container.innerHTML = cart.map(item => `
            <div class="cart-item">
                <h4>${item.name}</h4>
                <span>${item.price} EGP</span>

                <div>
                    <button class="minus" data-id="${item.id}">-</button>
                    <span>${item.quantity}</span>
                    <button class="plus" data-id="${item.id}">+</button>
                </div>

                <button class="remove" data-id="${item.id}">
                    Remove
                </button>
            </div>
        `).join("");

        total.innerText = CartService.getTotal() + " EGP";
    },

    changeQty(id, delta) {

        const cart = CartService.getCart();
        const item = cart.find(x => x.id === id);

        if (!item) return;

        CartService.updateQty(id, item.quantity + delta);

        this.render();
    },

    async checkout() {

        const addressId = AppHelper.getCookie("SelectedAddressId");

        if (!addressId) {
            alert("Select address first");
            return;
        }

        try {

            const res = await OrderService.createOrder({
                addressId,
                paymentMethod: CONSTANTS.PAYMENT_METHODS.CASH
            });

            CartService.clear();
            window.location.href = "/orders";

        } catch (err) {
            console.error(err);
            alert("Checkout failed");
        }
    }
};

document.addEventListener("DOMContentLoaded", () => {
    CartPage.init();
});