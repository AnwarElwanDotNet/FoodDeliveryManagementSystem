const PopularItemsController = {
    state: {
        items: []
    },

    async init() {
        try {
            const response = await MenuItemService.getPopular(30.0444, 31.2357, 5);
            const data = response?.data || response?.Data || response || [];
            this.state.items = data;
            this.render();
            this.bindEvents();
        } catch (error) {
            console.error("❌ Error loading popular items:", error);
        }
    },

    bindEvents() {
        const container = document.getElementById("popularItemsContainer");
        if (!container) return;

        container.addEventListener('click', (e) => {
            const btn = e.target.closest('.add-to-cart-btn');
            if (!btn) return;

            const item = JSON.parse(btn.dataset.item.replace(/&quot;/g, '"'));
            this.handleAddToCart(item, btn); // تمرير الزرار للدالة
        });
    },

    handleAddToCart(item, buttonElement) {
        const cartItem = {
            id: item.id,
            name: item.menuItemAname || item.menuItemEname,
            price: item.price,
            restaurantId: item.restaurantId,
            quantity: 1
        };

        const result = CartService.add(cartItem);

        if (result.success) {
            CartService.updateBadge();
            this.showFeedback(buttonElement); // استدعاء رد الفعل المرئي
        } else {
            alert(`⚠️ ${result.message}`);
        }
    },

    showFeedback(button) {
        const originalText = button.innerText;
        button.innerText = "✅ Added!";
        button.classList.replace('btn-danger', 'btn-success');

        setTimeout(() => {
            button.innerText = originalText;
            button.classList.replace('btn-success', 'btn-danger');
        }, 2000);
    },

    render() {
        const container = document.getElementById("popularItemsContainer");
        if (!container) return;

        if (this.state.items.length === 0) {
            container.innerHTML = '<p class="text-center">No popular items found.</p>';
            return;
        }

        const chunks = [];
        for (let i = 0; i < this.state.items.length; i += 4) {
            chunks.push(this.state.items.slice(i, i + 4));
        }

        container.innerHTML = chunks.map((chunk, index) => `
            <div class="carousel-item ${index === 0 ? 'active' : ''}" data-bs-interval="10000">
                <div class="row gx-3 align-items-center">
                    ${chunk.map(item => `
                        <div class="col-sm-6 col-md-3 mb-5">
                            <div class="card card-span h-100 rounded-3" style="height: 380px !important;">
                                <img class="img-fluid rounded-3" 
                                     style="height: 200px !important; width: 100%; object-fit: cover;" 
                                     src="${item.imageUrl || '/images/no-image.png'}" 
                                     alt="${item.menuItemAname}" />
                                <div class="card-body">
                                    <h5 class="fw-bold text-truncate">${item.menuItemAname || item.menuItemEname}</h5>
                                    <div class="mb-2">
                                        <span class="text-warning me-2"><i class="fas fa-map-marker-alt"></i></span>
                                        <span class="text-primary">${item.restaurantName || 'Burger Arena'}</span>
                                    </div>
                                    <span class="text-1000 fw-bold fs-1">₹${item.price}</span>
                                </div>
                                <div class="d-grid px-3 pb-3">
                                    <button class="btn btn-lg btn-danger add-to-cart-btn" 
                                            data-item='${JSON.stringify(item).replace(/"/g, '&quot;')}'>
                                        Add to Cart
                                    </button>
                                </div>
                            </div>
                        </div>
                    `).join("")}
                </div>
            </div>
        `).join("");
    }
};

document.addEventListener('DOMContentLoaded', () => PopularItemsController.init());