const CategoryService = {
    // استخدمنا ApiClient عشان يتعامل مع الـ JSON والـ Headers تلقائياً
    getAllCategories: async () => {
        try {
            return await ApiClient.get(CONSTANTS.API.CATEGORY.GET_ALL_WITH_IMAGES);
        } catch (error) {
            console.error('❌ Error in CategoryService:', error);
            throw error;
        }
    },

    // ميثود جلب البانرات الترويجية بناءً على العدد المطلوب
    getPromotionalBanners: async (count = 3) => {
        try {
            const url = `${CONSTANTS.API.CATEGORY.BASE}/GetPromotionalBanners?count=${count}`;
            return await ApiClient.get(url);
        } catch (error) {
            console.error('❌ Error fetching promotional banners:', error);
            throw error;
        }
    }
};