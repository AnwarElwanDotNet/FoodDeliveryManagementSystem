const OrderService = {

    createOrder(addressId, paymentMethod) {

        // ✅ FIX: support object or params
        if (typeof addressId === "object") {
            const dto = addressId;

            const cart = CartService.getCart();

            if (!cart || cart.length === 0) {
                throw new Error("Cart is empty");
            }

            const totalPrice = CartService.getTotal();

            const orderDto = {
                userId: AppHelper.getCookie("UserId"),
                restaurantId: cart[0].restaurantId,
                addressId: dto.addressId,
                paymentMethod: dto.paymentMethod,
                totalPrice: totalPrice,
                items: (dto.items || cart).map(item => ({
                    menuItemId: item.id,
                    quantity: item.quantity,
                    price: item.price
                }))
            };

            return ApiClient.post("/api/Order", orderDto);
        }

        // old style (backward compatibility)
        const cart = CartService.getCart();

        if (!cart || cart.length === 0) {
            throw new Error("Cart is empty");
        }

        const totalPrice = CartService.getTotal();

        const orderDto = {
            userId: AppHelper.getCookie("UserId"),
            restaurantId: cart[0].restaurantId,
            addressId,
            paymentMethod,
            totalPrice: totalPrice,
            items: cart.map(item => ({
                menuItemId: item.id,
                quantity: item.quantity,
                price: item.price
            }))
        };

        return ApiClient.post("/api/Order", orderDto);
    },

    getUserOrders(page = 1, pageSize = 10) {
        return ApiClient.get(`/api/Order/GetAll`);
    },

    getById(id) {
        if (!id) throw new Error("Order Id is required");
        return ApiClient.get(`/api/Order/${id}`);
    }
};