const HomePage = {

    state: {
        page: 1,
        pageSize: 20,
        isLoading: false,
        hasMore: true,
        items: []
    },

    init() {
        this.bindEvents();
        this.loadRestaurants(true);
    },

    bindEvents() {
        document.getElementById("loadMoreBtn")
            ?.addEventListener("click", () => this.loadRestaurants());

        document.getElementById("restaurantsContainer")
            ?.addEventListener("click", (e) => {
                const card = e.target.closest(".restaurant-card");
                if (!card) return;

                const id = card.dataset.id;
                if (id) {
                    window.location.href = `/Restaurant/Details/${id}`;
                }
            });
    },

    async loadRestaurants(reset = false) {

        if (this.state.isLoading || !this.state.hasMore) return;

        this.state.isLoading = true;

        try {

            // 1️⃣ Reset state
            if (reset) {
                this.state.page = 1;
                this.state.items = [];
                this.state.hasMore = true;
                this.clearUI();
            }

            // 2️⃣ Call API
            const response = await RestaurantService.getNearby(
                this.state.page,
                this.state.pageSize
            );

            console.log("FULL RESPONSE:", response);

            // 3️⃣ Safe extraction (handles any API shape)
            const apiData =
                response?.data ??
                response ??
                {};

            const restaurants =
                apiData?.data ??
                apiData?.items ??
                [];

            const totalPages =
                apiData?.totalPages ??
                1;

            const totalCount =
                apiData?.totalCount ??
                null;

            // 4️⃣ Stop if empty
            if (!Array.isArray(restaurants) || restaurants.length === 0) {
                this.state.hasMore = false;
                return;
            }

            // 5️⃣ Normalize IDs
            const getId = x => x?.id ?? x?.Id;

            const existingIds = new Set(
                this.state.items.map(getId).filter(Boolean)
            );

            const newItems = restaurants.filter(r => {
                const id = getId(r);
                return id && !existingIds.has(id);
            });

            // 6️⃣ Append + render only new items
            if (newItems.length > 0) {
                this.state.items.push(...newItems);
                this.render(newItems);
            }

            // 7️⃣ Pagination logic (100% stable)
            const currentPage = this.state.page;
            const nextPage = currentPage + 1;

            // لو API رجّع count نستخدمه (أدق)
            if (typeof totalCount === "number") {
                const loadedCount = this.state.items.length;
                this.state.hasMore = loadedCount < totalCount;
            } else {
                this.state.hasMore = currentPage < totalPages;
            }

            if (this.state.hasMore) {
                this.state.page = nextPage;
            }

        } catch (error) {
            console.error("Restaurant load failed:", error);
        } finally {
            this.state.isLoading = false;
        }
    },
    clearUI() {
        const container = document.getElementById("restaurantsContainer");
        if (container) container.innerHTML = "";
    },

    render(restaurants) {

        const container = document.getElementById("restaurantsContainer");
        if (!container) return;

        const html = restaurants.map(r => {

            const id = r.id ?? r.Id;
            const name = r.restaurantEname ?? r.RestaurantEname ?? "";
            const rating = r.rating ?? r.Rating ?? 0;
            const image = r.imageUrl ?? r.ImageUrl ?? "assets/img/gallery/food-world.png";
            const isOpen = r.isOpen ?? r.IsOpen;

            return `

                 <div class="col-sm-6 col-md-4 col-lg-3 h-100 mb-5">
                <div class="card card-span h-100 text-white rounded-3 restaurant-card" data-id="${id}">
                    <img class="img-fluid rounded-3 h-100" src="${image}" alt="${name}" />
                    <div class="card-img-overlay ps-0"><span class="badge bg-danger p-2 ms-3"><i class="fas fa-tag me-2 fs-0"></i><span class="fs-0">20% off</span></span><span class="badge bg-primary ms-2 me-1 p-2"><i class="fas fa-clock me-1 fs-0"></i><span class="fs-0">Fast</span></span></div>
                    <div class="card-body ps-0">
                        <div class="d-flex align-items-center mb-3">
                            <img class="img-fluid" src="~/Ui/assets/img/gallery/food-world-logo.png" alt="" />
                            <div class="flex-1 ms-3">
                                <h5 class="mb-0 fw-bold text-1000">${name}</h5><span class="text-primary fs--1 me-1"><i class="fas fa-star"></i>
                                </span><span class="mb-0 text-primary">${rating}</span>
                            </div>
                        </div>
                        ${isOpen
                    ? `<span class="badge bg-soft-success p-2">
                     <span class="fw-bold fs-1 text-success">Open Now</span>
                   </span>`
                    : `<span class="badge bg-soft-danger p-2">
                     <span class="fw-bold fs-1 text-danger">Closed</span>
                   </span>`
                }
                    </div>
                </div>
            </div>
            `;
        }).join("");

        container.insertAdjacentHTML("beforeend", html);
    }
};

document.addEventListener("DOMContentLoaded", () => {
    HomePage.init();
});