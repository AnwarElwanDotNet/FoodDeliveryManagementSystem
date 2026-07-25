var FoodCategoriesController = {
    state: {
        categories: []
    },

    async init() {
        try {
            const response = await CategoryService.getAllCategories();
            this.state.categories = response?.data?.data || response?.data || [];
            this.render();
            this.bindEvents();
        } catch (error) {
            console.error("❌ Error loading categories:", error);
        }
    },

    render() {
        const container = document.getElementById('foodCategoriesContainer');
        if (!container) return;

        if (this.state.categories.length === 0) {
            container.innerHTML = '<p class="text-center">No categories found.</p>';
            return;
        }

        const chunks = [];
        for (let i = 0; i < this.state.categories.length; i += 6) {
            chunks.push(this.state.categories.slice(i, i + 6));
        }

        container.innerHTML = chunks.map((chunk, index) => `
            <div class="carousel-item ${index === 0 ? 'active' : ''}" data-bs-interval="10000">
                <div class="row h-100 align-items-center">
                    ${chunk.map(cat => `
                        <div class="col-sm-6 col-md-4 col-xl mb-5 h-100">
                            <div class="card card-span h-100 rounded-circle category-item" data-id="${cat.id}" style="cursor: pointer;">
                                <!-- هنا التعديل: ضفنا أبعاد ثابتة مع object-fit: cover لضمان قص الصورة بشكل دائري -->
                                <img class="img-fluid rounded-circle" 
                                     style="width: 150px; height: 150px; object-fit: cover; margin: 0 auto;" 
                                     src="${cat.imageUrl}" 
                                     alt="${cat.categoryEname}" />
                                <div class="card-body ps-0">
                                    <h5 class="text-center fw-bold text-1000 text-truncate mb-2">${cat.categoryAname}</h5>
                                </div>
                            </div>
                        </div>
                    `).join("")}
                </div>
            </div>
        `).join("");

        const carouselElement = document.getElementById('carouselSearchByFood');
        if (carouselElement) {
            const existingCarousel = bootstrap.Carousel.getInstance(carouselElement);
            if (existingCarousel) existingCarousel.dispose();
            new bootstrap.Carousel(carouselElement, { touch: false, interval: false });
        }
    },

    bindEvents() {
        const container = document.getElementById('foodCategoriesContainer');
        if (!container) return;

        const newContainer = container.cloneNode(true);
        container.parentNode.replaceChild(newContainer, container);

        newContainer.addEventListener('click', (e) => {
            const card = e.target.closest('.category-item');
            if (!card) return;
            const categoryId = card.dataset.id;
            console.log('Category clicked:', categoryId);
        });
    }
};

document.addEventListener('DOMContentLoaded', () => FoodCategoriesController.init());ص