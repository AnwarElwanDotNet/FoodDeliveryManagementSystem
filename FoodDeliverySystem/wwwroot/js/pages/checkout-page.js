const CheckoutPage = {

    state: {
        cart: [],
        paymentMethod: null,
        isProcessing: false
    },

    init() {
        this.loadCart();
        this.renderSummary();
        this.bindEvents();
        this.setupPaymentSelection();
    },

    loadCart() {
        this.state.cart = CartService.getCart();
    },

    setupPaymentSelection() {
        document.querySelectorAll('.payment-method').forEach(el => {
            el.addEventListener('click', function () {
                document.querySelectorAll('.payment-method').forEach(m => m.classList.remove('active'));
                this.classList.add('active');

                const method = this.dataset.method;
                CheckoutPage.state.paymentMethod = method;

                const errorEl = document.getElementById('paymentError');
                if (errorEl) errorEl.style.display = 'none';

                console.log('✅ Payment method selected:', method);
                console.log('🔍 Payment method stored in state:', CheckoutPage.state.paymentMethod);
            });
        });

        if (sessionStorage.getItem('forceClearCart')) {
            sessionStorage.removeItem('forceClearCart');
        }
    },

    bindEvents() {
        document.getElementById("confirmOrderBtn")
            ?.addEventListener("click", () => this.placeOrder());
    },

    renderSummary() {
        const container = document.getElementById("checkoutSummary");
        const totalEl = document.getElementById("checkoutTotal");

        if (!container) return;

        const cart = this.state.cart;

        if (!cart.length) {
            container.innerHTML = "<p>Cart is empty</p>";
            if (totalEl) totalEl.innerText = "0 EGP";
            document.getElementById('itemCount').textContent = '0 items';
            return;
        }

        container.innerHTML = cart.map(item => `
            <div class="order-item">
                <span class="item-name">${item.name}</span>
                <span class="item-price">${item.quantity} × ${item.price} EGP</span>
            </div>
        `).join("");

        document.getElementById('itemCount').textContent = `${cart.length} items`;

        if (totalEl) {
            totalEl.innerText = CartService.getTotal() + " EGP";
        }

        this.updateTotals();
    },

    updateTotals() {
        const subtotal = CartService.getTotal();
        const deliveryFee = subtotal > 200 ? 0 : 30;
        const total = subtotal + deliveryFee;

        document.getElementById('subtotalAmount').textContent = `${subtotal.toFixed(2)} EGP`;
        document.getElementById('deliveryFeeAmount').textContent = `${deliveryFee.toFixed(2)} EGP`;
        document.getElementById('totalAmount').textContent = `${total.toFixed(2)} EGP`;
    },

    async placeOrder() {
        if (this.state.isProcessing) return;

        if (!this.state.cart.length) {
            alert("Cart is empty");
            return;
        }

        if (!this.state.paymentMethod) {
            const errorEl = document.getElementById('paymentError');
            if (errorEl) {
                errorEl.style.display = 'block';
                errorEl.textContent = '⚠️ Please select a payment method before confirming your order.';
            } else {
                alert('⚠️ Please select a payment method first (Cash or Online)');
            }
            return;
        }

        this.state.isProcessing = true;

        const btn = document.getElementById("confirmOrderBtn");
        const btnText = document.getElementById("confirmBtnText");
        const spinner = document.getElementById("confirmSpinner");
        btn.disabled = true;
        btnText.textContent = "Processing...";
        spinner.classList.add("active");

        try {
            await CartService.saveCartToBackend();
            console.log("✅ Cart saved to backend");

            const result = await OrderService.createOrder({
                paymentMethod: this.state.paymentMethod,
                items: this.state.cart.map(item => ({
                    menuItemId: item.id,
                    quantity: item.quantity,
                    price: item.price,
                    optionIds: item.options?.map(o => o.id) || []
                }))
            });

            console.log("✅ Order created:", result);

            let orderId = result?.data?.id ||
                result?.data?.orderId ||
                result?.id ||
                result?.orderId ||
                result?.data ||
                result;

            if (typeof orderId === 'object' && orderId !== null) {
                orderId = orderId.id || orderId.orderId || Object.values(orderId).find(val =>
                    typeof val === 'string' && val.length === 36
                );
            }

            let totalPrice = result?.data?.total || result?.total || CartService.getTotal();

            console.log("🔍 Extracted Order ID:", orderId);
            console.log("🔍 Extracted Total Price:", totalPrice);

            if (!orderId) {
                alert("Order created but no ID returned");
                window.location.href = "/orders";
                return;
            }

            localStorage.removeItem('cart');
            sessionStorage.clear();
            this.state.cart = [];
            this.renderSummary();

            const badge = document.getElementById('cartBadge');
            if (badge) badge.textContent = '0';

            const itemCount = document.getElementById('itemCount');
            if (itemCount) itemCount.textContent = '0 items';

            document.getElementById('subtotalAmount').textContent = '0.00 EGP';
            document.getElementById('deliveryFeeAmount').textContent = '0.00 EGP';
            document.getElementById('totalAmount').textContent = '0.00 EGP';

            if ('serviceWorker' in navigator) {
                const registrations = await navigator.serviceWorker.getRegistrations();
                for (let registration of registrations) {
                    await registration.unregister();
                    console.log("🗑️ ServiceWorker unregistered");
                }
            }

            console.log("🔍 Payment Method in state:", this.state.paymentMethod);
            console.log("🔍 Comparing with ONLINE:", this.state.paymentMethod === "ONLINE");

            if (this.state.paymentMethod === "ONLINE") {
                console.log("🔄 ONLINE: Going to payment page for order:", orderId);
                sessionStorage.setItem('pendingOrderId', orderId);
                sessionStorage.setItem('pendingOrderTotal', totalPrice);

                // ✅ استخدام Query String بدلاً من Route Parameter
                const paymentUrl = `/Payment/Index`;
                console.log("🔄 Full URL:", paymentUrl);
                window.location.href = paymentUrl;
            } else {
                console.log("🔄 CASH: Creating cash payment and going to order details");
                await PaymentService.createPayment({
                    orderId: orderId,
                    paymentMethod: this.state.paymentMethod,
                    amount: totalPrice
                });
                window.location.href = `/orders/details/${orderId}`;
            }

        } catch (error) {
            console.error("Order failed:", error);
            alert(error.message || "Failed to place order");

            const btn = document.getElementById("confirmOrderBtn");
            const btnText = document.getElementById("confirmBtnText");
            const spinner = document.getElementById("confirmSpinner");
            btn.disabled = false;
            btnText.textContent = "Confirm Order";
            spinner.classList.remove("active");
            this.state.isProcessing = false;
        }
    }
};

document.addEventListener("DOMContentLoaded", function () {
    CheckoutPage.init();
});