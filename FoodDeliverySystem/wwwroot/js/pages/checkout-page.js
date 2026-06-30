const CheckoutPage = {

    state: {
        cart: [],
        selectedAddressId: null,
        paymentMethod: CONSTANTS.PAYMENT_METHODS.CASH,
        isProcessing: false
    },

    init() {
        this.loadCart();
        this.renderSummary();
        this.bindEvents();
    },

    loadCart() {
        this.state.cart = CartService.getCart();
    },

    bindEvents() {

        document.getElementById("confirmOrderBtn")
            ?.addEventListener("click", () => this.placeOrder());

        document.getElementById("paymentMethod")
            ?.addEventListener("change", (e) => {
                this.state.paymentMethod = e.target.value;
            });

        // Event delegation (important fix)
        document.addEventListener("click", (e) => {

            const el = e.target.closest(".address-option");

            if (!el) return;

            this.state.selectedAddressId = el.dataset.id;

            document
                .querySelectorAll(".address-option")
                .forEach(x => x.classList.remove("active"));

            el.classList.add("active");
        });
    },

    renderSummary() {

        const container = document.getElementById("checkoutSummary");
        const totalEl = document.getElementById("checkoutTotal");

        if (!container) return;

        const cart = this.state.cart;

        if (!cart.length) {
            container.innerHTML = "<p>Cart is empty</p>";
            totalEl.innerText = "0 EGP";
            return;
        }

        container.innerHTML = cart.map(item => `
            <div class="checkout-item">
                <span>${item.name}</span>
                <span>${item.quantity} × ${item.price} EGP</span>
            </div>
        `).join("");

        totalEl.innerText = CartService.getTotal() + " EGP";
    },

    async placeOrder() {

        if (this.state.isProcessing) return;

        if (!this.state.selectedAddressId) {
            alert("Please select an address");
            return;
        }

        if (!this.state.cart.length) {
            alert("Cart is empty");
            return;
        }

        this.state.isProcessing = true;

        try {

            UI?.showLoading?.("#checkoutSection");

            const result = await OrderService.createOrder({
                addressId: this.state.selectedAddressId,
                paymentMethod: this.state.paymentMethod,
                items: this.state.cart
            });

            CartService.clear();

            alert("Order placed successfully");

            const orderId = result?.data?.id || result?.id;

            window.location.href = `/orders/${orderId || ""}`;

        } catch (error) {

            console.error("Order failed:", error);

            alert("Failed to place order");

        } finally {

            this.state.isProcessing = false;
            UI?.hideLoading?.("#checkoutSection");
        }
    }
};

document.addEventListener("DOMContentLoaded", () => {
    CheckoutPage.init();
});