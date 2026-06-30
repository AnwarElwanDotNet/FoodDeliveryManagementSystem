const AddressService = {

    getUserAddresses(userId) {

        if (!userId) {
            throw new Error("User Id is required");
        }

        return ApiClient.get(`/api/address/GetByUserId/${userId}`);
    },

    getById(id) {

        return ApiClient.get(`/api/address/GetById/${id}`);
    },

    create(addressDto) {
        return ApiClient.post("/api/address", addressDto);
    },

    update(id, addressDto) {
        return ApiClient.put(`/api/address/${id}`, addressDto);
    },

    delete(id) {
        return ApiClient.delete(`/api/address/${id}`);
    }
};