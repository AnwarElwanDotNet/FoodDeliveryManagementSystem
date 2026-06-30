const OrdersPage = {

    state: {
        orders: [],
        isLoading: false
    },

    init() {
        this.loadOrders();
    },

    async loadOrders() {

        if (this.state.isLoading) return;

        this.state.isLoading = true;

        try {

            const response = await OrderService.getUserOrders();

            const orders = response?.data || response?.Data || response;

            if (!Array.isArray(orders)) return;

            this.state.orders = orders;

            this.renderOrders();

        } catch (error) {
            console.error("Error loading orders:", error);
        } finally {
            this.state.isLoading = false;
        }
    },

    renderOrders() {

        const container = document.getElementById("ordersContainer");
        if (!container) return;

        container.innerHTML = "";

        this.state.orders.forEach(order => {

            const card = document.createElement("div");
            card.className = "order-card";

            card.innerHTML = `
                <div>
                    <h4>Order #${order.id}</h4>
                    <p>Status: ${CONSTANTS.ORDER_STATUS_TEXT[order.status] ?? "Unknown"}</p>
                    <p>Total: ${order.totalPrice ?? 0} EGP</p>
                </div>

                <button class="details-btn">Details</button>
            `;

            card.querySelector(".details-btn")
                .addEventListener("click", () => {
                    window.location.href = `/orders/${order.id}`;
                });

            container.appendChild(card);
        });
    }
};

document.addEventListener("DOMContentLoaded", () => {
    OrdersPage.init();
});