const RestaurantService = {

    getNearby(page = 1, pageSize = 20) {

        const url =
            `${CONSTANTS.API.RESTAURANT.NEARBY}?page=${page}&pageSize=${pageSize}`;

        return ApiClient.get(url);
    },

    getById(id) {
        if (!id) throw new Error("Restaurant Id is required");

        const url = `${CONSTANTS.API.RESTAURANT.BASE}/${id}`;

        return ApiClient.get(url);
    },

    getAll() {

        const url = `${CONSTANTS.API.RESTAURANT.BASE}/GetAll`;

        return ApiClient.get(url);
    }
};