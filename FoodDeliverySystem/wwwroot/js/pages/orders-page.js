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
            console.log("📦 Orders response:", response);

            // ✅ FIX: استخراج البيانات بشكل صحيح
            const orders = response?.data || response || [];

            if (!Array.isArray(orders)) {
                console.warn("⚠️ Orders is not an array:", orders);
                this.state.orders = [];
                this.renderOrders();
                return;
            }

            this.state.orders = orders;
            this.renderOrders();

        } catch (error) {
            console.error("Error loading orders:", error);
            this.state.orders = [];
            this.renderOrders();
        } finally {
            this.state.isLoading = false;
        }
    },

    renderOrders() {

        const container = document.getElementById("ordersContainer");
        if (!container) return;

        if (!this.state.orders.length) {
            container.innerHTML = `
                <div class="text-center py-5">
                    <i class="fas fa-receipt fa-4x text-muted mb-4"></i>
                    <h4 class="fw-bold">No orders yet</h4>
                    <p class="text-muted">Start ordering from your favorite restaurants!</p>
                    <a href="/" class="btn btn-warning mt-3">Browse Restaurants</a>
                </div>
            `;
            return;
        }

        container.innerHTML = this.state.orders.map(order => `
            <div class="card border-0 shadow-sm rounded-4 mb-3 order-card">
                <div class="card-body p-4">
                    <div class="d-flex justify-content-between align-items-center flex-wrap gap-3">
                        <div>
                            <h5 class="fw-bold mb-1">Order #${order.id?.substring(0, 8) || 'N/A'}</h5>
                            <small class="text-muted">${order.createdDate ? new Date(order.createdDate).toLocaleDateString() : 'N/A'}</small>
                        </div>
                        <div>
                            <span class="badge bg-${order.currentState === 'Delivered' ? 'success' : 'warning'} fs-6 p-2">
                                ${order.currentState || 'Pending'}
                            </span>
                        </div>
                        <div>
                            <span class="fw-bold text-warning fs-5">${order.totalPrice || 0} EGP</span>
                        </div>
                        <a href="/orders/details/${order.id}" class="btn btn-outline-warning">
                            <i class="fas fa-eye"></i> Details
                        </a>
                    </div>
                </div>
            </div>
        `).join('');
    }
};

document.addEventListener("DOMContentLoaded", () => {
    OrdersPage.init();
});