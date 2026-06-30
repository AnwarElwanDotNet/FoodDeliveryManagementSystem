const RestaurantDetailsPage = {

    state: {
        restaurantId: null,
        restaurant: null,
        menu: []
    },

    async init() {

        this.state.restaurantId =
            AppHelper.getIdFromPath() ||
            AppHelper.getQueryParam("id");

        if (!this.state.restaurantId) {
            console.error("Restaurant ID missing");
            return;
        }

        await this.loadRestaurant();
        await this.loadMenu();
        this.bindEvents();
    },

    async loadRestaurant() {

        try {

            const response = await RestaurantService.getById(
                this.state.restaurantId
            );

            this.state.restaurant = response?.data || response?.Data || response;

            this.renderRestaurantInfo();

        } catch (error) {
            console.error("Error loading restaurant:", error);
        }
    },

    async loadMenu() {

        try {

            const response = await MenuService.getRestaurantMenu(
                this.state.restaurantId
            );

            this.state.menu = response?.data || response?.Data || response;

            this.renderMenu();

        } catch (error) {
            console.error("Error loading menu:", error);
        }
    },

    bindEvents() {
        // future filters or sorting
    },

    renderRestaurantInfo() {

        const r = this.state.restaurant;
        const container = document.getElementById("restaurantInfo");

        if (!container || !r) return;

        container.innerHTML = `
            <h2>${r.restaurantEname}</h2>
            <p>Rating: ${r.rating ?? 0}</p>
            <span>${r.isOpen ? "Open" : "Closed"}</span>
        `;
    },

    renderMenu() {

        const container = document.getElementById("menuContainer");
        if (!container) return;

        container.innerHTML = "";

        this.state.menu.forEach(item => {

            const card = document.createElement("div");
            card.className = "menu-item";

            card.innerHTML = `
                <h4>${item.name}</h4>
                <p>${item.description ?? ""}</p>
                <span>${item.price} EGP</span>
                <button class="add-to-cart">Add</button>
            `;

            card.querySelector(".add-to-cart")
                .addEventListener("click", () => {
                    this.addToCart(item);
                });

            container.appendChild(card);
        });
    },

    addToCart(item) {

        try {

            CartService.addItem({
                id: item.id,
                name: item.name,
                price: item.price,
                restaurantId: this.state.restaurantId,
                quantity: 1
            });

            alert("Added to cart!");

        } catch (error) {
            alert(error.message);
        }
    }
};

document.addEventListener("DOMContentLoaded", () => {
    RestaurantDetailsPage.init();
});