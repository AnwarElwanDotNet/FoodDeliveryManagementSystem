const OrderService = {

    // ============================================================
    // CREATE ORDER 🔥
    // ============================================================
    createOrder(orderData) {
        const cart = CartService.getCart();

        if (!cart || cart.length === 0) {
            throw new Error("Cart is empty");
        }

        const payload = {
            paymentMethod: orderData.paymentMethod || CONSTANTS.PAYMENT_METHODS.CASH,
            items: (orderData.items || cart).map(item => ({
                menuItemId: item.id || item.menuItemId,
                quantity: item.quantity,
                price: item.price,
                optionIds: item.options?.map(o => o.id) || item.optionIds || []
            }))
        };

        console.log("🔄 Creating order:", payload);

        // ✅ التعديل: استخدام Promise جديد مع回调
        return new Promise((resolve, reject) => {
            ApiClient.post(
                "/api/Order",
                payload,
                (response) => {
                    console.log("✅ Order API Response:", response);
                    resolve(response);
                },
                (error) => {
                    console.error("❌ Order API Error:", error);
                    reject(error);
                },
                true
            );
        });
    },

    // ============================================================
    // GET USER ORDERS 🔥
    // ============================================================
    getUserOrders() {
        return ApiClient.get("/api/Order/User");
    },

    // ============================================================
    // GET ORDER BY ID
    // ============================================================
    getOrderById(id) {
        if (!id) throw new Error("Order Id is required");
        return ApiClient.get(`/api/Order/${id}`);
    },

    // ============================================================
    // GET ALL ORDERS (Admin)
    // ============================================================
    getAllOrders() {
        return ApiClient.get("/api/Order/GetAll");
    },

    // ============================================================
    // UPDATE ORDER STATUS 🔥
    // ============================================================
    updateOrderStatus(orderId, status) {
        if (!orderId) throw new Error("Order Id is required");
        if (!status) throw new Error("Status is required");
        return ApiClient.patch(`/api/Order/${orderId}/status`, { status });
    },

    // ============================================================
    // ASSIGN DRIVER
    // ============================================================
    assignDriver(orderId, driverId) {
        if (!orderId) throw new Error("Order Id is required");
        if (!driverId) throw new Error("Driver Id is required");
        return ApiClient.patch(`/api/Order/AssignDriver/${orderId}`, { driverId });
    }
};