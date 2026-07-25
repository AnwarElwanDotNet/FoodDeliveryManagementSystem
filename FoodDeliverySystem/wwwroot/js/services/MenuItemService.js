const MenuItemService = {

    // ميثود جلب الـ Popular بناءً على الـ Location
    getPopular(lat, lng, count = 5) {
        // بنبني الـ URL بنفس منطق شغلك المعتاد
        const url = `${CONSTANTS.API.MENU_ITEM.BASE}/Popular?lat=${lat}&lng=${lng}&count=${count}`;

        // بيرجع Promise زي ما `ApiClient.get` عندك شغال
        return ApiClient.get(url);
    },

    // لو احتجت تجيب تفاصيل وجبة واحدة
    getById(id) {
        return ApiClient.get(`${CONSTANTS.API.MENU_ITEM.BASE}/${id}`);
    }
};