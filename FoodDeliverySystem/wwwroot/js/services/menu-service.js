const MenuService = {

    getRestaurantMenu(restaurantId) {

        if (!restaurantId) {
            throw new Error("Restaurant Id is required");
        }

        return ApiClient.get(`/api/MenuItem/ByRestaurant/${restaurantId}`);
    },

    getItemById(itemId) {

        if (!itemId) {
            throw new Error("Menu Item Id is required");
        }

        return ApiClient.get(`/api/MenuItem/${itemId}`);
    },

    search(restaurantId, keyword) {

        const url = `/api/MenuItem/GetAll?restaurantId=${restaurantId}&keyword=${keyword}`;

        return ApiClient.get(url);
    },

    getCategoryItems(restaurantId, categoryId) {

        return ApiClient.get(
            `/api/MenuItem/ByCategory/${categoryId}`
        );
    }
};