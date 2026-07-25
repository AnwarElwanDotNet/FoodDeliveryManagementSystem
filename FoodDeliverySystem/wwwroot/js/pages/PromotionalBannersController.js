const PromotionalBannersController = {
    async init() {
        try {
            // جلب البانرات الترويجية باستخدام خدمة الـ Category
            const response = await CategoryService.getPromotionalBanners(3);
            const banners = response?.data || response?.Data || response || [];

            if (!banners || banners.length === 0) {
                console.warn("⚠️ No promotional banners found.");
                return;
            }

            // المرور على البانرات وتوزيعها على الـ IDs الثلاثة المجهزة مسبقاً
            banners.forEach((banner, index) => {
                const sectionId = `promo-${index + 1}`;
                const section = document.getElementById(sectionId);

                if (!section) return;

                // 1. تحديث الصورة
                const img = section.querySelector('.promo-img');
                if (img && banner.imageUrl) {
                    img.src = banner.imageUrl;
                    img.alt = banner.categoryAname || banner.categoryEname || 'Banner Image';
                }

                // 2. تحديث العنوان (الاسم العربي أو الإنجليزي حسب المتاح)
                const title = section.querySelector('.promo-title');
                if (title) {
                    const categoryName = banner.categoryAname || banner.categoryEname || '';
                    title.innerHTML = `Best deals <span class="text-primary">${categoryName}</span>`;
                }

                // 3. تحديث الوصف (لو حابب تعرض وصف الكاتيجوري أوتوماتيك)
                const desc = section.querySelector('.promo-desc');
                if (desc && banner.description) {
                    desc.textContent = banner.description;
                }

                // ملاحظة: تم إزالة برمجية زرار الـ Proceed to order والاكتفاء بعرضه فقط
            });

        } catch (error) {
            console.error("❌ Error loading promotional banners:", error);
        }
    }
};

// تفعيل الكنترولر فور اكتمال تحميل الصفحة
document.addEventListener('DOMContentLoaded', () => {
    PromotionalBannersController.init();
});