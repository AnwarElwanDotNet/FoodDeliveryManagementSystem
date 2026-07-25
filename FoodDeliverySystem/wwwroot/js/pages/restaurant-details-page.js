// ============================================================
// restaurant-details-page.js - FINAL VERSION 🔥
// ============================================================

const RestaurantDetailsPage = {

    state: {
        restaurantId: null,
        restaurant: null,
        menuItems: [],
        categories: [],
        cartItems: [],
        currentItem: null,
        selectedOptions: [],
        quantity: 1,
        isCartFromSameRestaurant: true
    },

    // ============================================================
    // INIT
    // ============================================================

    async init() {

        this.state.restaurantId =
            AppHelper.getIdFromPath() ||
            AppHelper.getQueryParam("id");

        if (!this.state.restaurantId) {
            console.error("❌ Restaurant ID missing");
            this.showError("Restaurant not found");
            return;
        }

        console.log("🟢 Loading restaurant:", this.state.restaurantId);

        await this.loadRestaurantDetails();
        this.loadCart();
        this.bindEvents();
        this.updateCartUI();
    },

    // ============================================================
    // LOAD RESTAURANT DETAILS
    // ============================================================

    async loadRestaurantDetails() {

        try {
            const url = `${CONSTANTS.API.RESTAURANT.BASE}/details/${this.state.restaurantId}`;
            const response = await ApiClient.get(url);
            console.log("📦 API Response:", response);

            const data = response?.data || response?.Data || response;

            if (!data || !data.id) {
                throw new Error("Invalid restaurant data");
            }

            this.state.restaurant = data;
            this.state.menuItems = data.menuItems || [];
            this.state.categories = data.categories || [];

            this.renderHero(data);
            this.renderInfoCard(data);
            this.renderCategories(data.categories || []);
            this.renderMenu(data.menuItems || []);
            this.renderReviews(data);

            console.log("✅ Restaurant loaded successfully");

        } catch (error) {
            console.error("❌ Error loading restaurant:", error);
            this.showError("Failed to load restaurant details");
        }
    },

    // ============================================================
    // RENDER HERO GALLERY
    // ============================================================

    renderHero(restaurant) {

        const images = restaurant.images || [];

        const mainImg = document.getElementById("heroMainImg");
        if (mainImg) {
            mainImg.src = images.length > 0 ? images[0] : (restaurant.logoUrl || "/images/no-image.png");
            mainImg.alt = restaurant.restaurantAname || restaurant.restaurantEname || "Restaurant";
        }

        const thumbsContainer = document.getElementById("heroThumbs");
        if (thumbsContainer) {
            if (images.length > 1) {
                thumbsContainer.innerHTML = images.slice(1, 4).map(img => `
                    <img src="${img}" alt="Restaurant photo" />
                `).join("");
            } else {
                thumbsContainer.innerHTML = "";
            }
        }

        const badge = document.getElementById("heroBadge");
        const badgeText = document.getElementById("heroBadgeText");

        if (restaurant.isOpen) {
            badge.classList.remove("closed");
            badgeText.textContent = "Open Now";
        } else {
            badge.classList.add("closed");
            badgeText.textContent = "Closed";
        }

        const showAllBtn = document.getElementById("showAllBtn");
        if (showAllBtn) {
            showAllBtn.style.display = images.length > 1 ? "flex" : "none";
            showAllBtn.onclick = () => {
                alert("📸 Photos:\n" + images.join("\n"));
            };
        }
    },

    // ============================================================
    // RENDER INFO CARD
    // ============================================================

    renderInfoCard(restaurant) {

        const nameEl = document.getElementById("restaurantName");
        if (nameEl) {
            nameEl.textContent = restaurant.restaurantAname || restaurant.restaurantEname || "Restaurant";
        }

        const logoEl = document.getElementById("restaurantLogo");
        if (logoEl) {
            logoEl.src = restaurant.logoUrl || "/images/no-image.png";
            logoEl.alt = restaurant.restaurantAname || "Logo";
        }

        const addressEl = document.getElementById("restaurantAddress");
        if (addressEl) {
            addressEl.textContent = restaurant.address || "No address provided";
        }

        const phoneEl = document.getElementById("restaurantPhone");
        if (phoneEl) {
            phoneEl.textContent = restaurant.phone || "No phone";
        }

        const descEl = document.getElementById("restaurantDescription");
        if (descEl) {
            descEl.textContent = restaurant.description || "";
        }

        const prepEl = document.getElementById("prepTime");
        if (prepEl) {
            prepEl.textContent = `${restaurant.preparationTimeMinutes || 30} min`;
        }

        const hoursEl = document.getElementById("hoursText");
        if (hoursEl) {
            const open = restaurant.openTime || "00:00";
            const close = restaurant.closeTime || "23:59";
            hoursEl.textContent = `${open} - ${close}`;
        }

        const avgRating = restaurant.averageRating || restaurant.rating || 0;
        const totalRatings = restaurant.totalRatings || 0;

        const starsContainer = document.getElementById("avgStarsInfo");
        if (starsContainer) {
            starsContainer.innerHTML = this.renderStars(avgRating);
        }

        const badgeEl = document.getElementById("avgRatingBadge");
        if (badgeEl) {
            badgeEl.textContent = avgRating.toFixed(1);
        }

        const totalEl = document.getElementById("totalRatingsInfo");
        if (totalEl) {
            totalEl.textContent = `(${totalRatings} reviews)`;
        }
    },

    // ============================================================
    // RENDER STARS
    // ============================================================

    renderStars(rating) {
        const fullStars = Math.floor(rating);
        const hasHalf = rating % 1 >= 0.5;
        const emptyStars = 5 - fullStars - (hasHalf ? 1 : 0);

        let html = '';
        for (let i = 0; i < fullStars; i++) {
            html += '<i class="fa-solid fa-star"></i>';
        }
        if (hasHalf) {
            html += '<i class="fa-solid fa-star-half-stroke"></i>';
        }
        for (let i = 0; i < emptyStars; i++) {
            html += '<i class="fa-regular fa-star"></i>';
        }
        return html;
    },

    // ============================================================
    // RENDER CATEGORIES
    // ============================================================

    renderCategories(categories) {

        const container = document.getElementById("catsRow");
        if (!container) return;

        if (!categories || categories.length === 0) {
            container.innerHTML = '<span class="cat-chip">No categories</span>';
            return;
        }

        container.innerHTML = categories.map(cat => `
            <span class="cat-chip">
                ${cat.categoryAname || cat.categoryEname || cat.name || "Category"}
            </span>
        `).join("");
    },

    // ============================================================
    // RENDER MENU
    // ============================================================

    renderMenu(menuItems) {

        const container = document.getElementById("menuContainer");
        if (!container) return;

        const badge = document.getElementById("itemCountBadge");
        if (badge) {
            badge.textContent = menuItems.length;
        }

        if (!menuItems || menuItems.length === 0) {
            container.innerHTML = `
                <div style="text-align:center;padding:40px;color:var(--text-light);">
                    <i class="fa-solid fa-utensils" style="font-size:40px;display:block;margin-bottom:12px;"></i>
                    <p>No menu items available</p>
                </div>
            `;
            return;
        }

        const grouped = this.groupMenuItemsByCategory(menuItems);
        this.renderCategoryTabs(Object.keys(grouped));

        container.innerHTML = "";

        Object.keys(grouped).forEach(categoryName => {

            const items = grouped[categoryName];

            const groupDiv = document.createElement("div");
            groupDiv.className = "menu-group";
            groupDiv.dataset.category = categoryName;

            groupDiv.innerHTML = `
                <div class="menu-group-title">
                    <i class="fa-solid fa-utensils"></i>
                    ${categoryName}
                </div>
                <div class="menu-items-grid">
                    ${items.map(item => this.renderMenuItem(item)).join('')}
                </div>
            `;

            container.appendChild(groupDiv);
        });

        this.activateTab(0);
    },

    // ============================================================
    // GROUP MENU ITEMS BY CATEGORY
    // ============================================================

    groupMenuItemsByCategory(items) {

        const grouped = {};

        items.forEach(item => {

            let categoryName = "Other";

            if (item.categoryName) {
                categoryName = item.categoryName;
            } else if (item.category) {
                categoryName = item.category;
            } else if (item.categoryId) {
                const cat = this.state.categories.find(c => c.id === item.categoryId);
                if (cat) {
                    categoryName = cat.categoryAname || cat.categoryEname || "Other";
                }
            }

            if (!grouped[categoryName]) {
                grouped[categoryName] = [];
            }

            grouped[categoryName].push(item);
        });

        return grouped;
    },

    // ============================================================
    // RENDER CATEGORY TABS
    // ============================================================

    renderCategoryTabs(categories) {

        const container = document.getElementById("catTabs");
        if (!container) return;

        if (!categories || categories.length === 0) {
            container.innerHTML = "";
            return;
        }

        container.innerHTML = categories.map((cat, index) => `
            <button class="cat-tab ${index === 0 ? 'active' : ''}" data-index="${index}" data-category="${cat}">
                ${cat}
            </button>
        `).join("");

        container.querySelectorAll(".cat-tab").forEach(btn => {
            btn.addEventListener("click", (e) => {
                const category = e.target.dataset.category;
                this.filterMenuByCategory(category);
                this.activateTab(parseInt(e.target.dataset.index));
            });
        });
    },

    // ============================================================
    // ACTIVATE TAB
    // ============================================================

    activateTab(index) {
        const tabs = document.querySelectorAll(".cat-tab");
        tabs.forEach((tab, i) => {
            tab.classList.toggle("active", i === index);
        });
    },

    // ============================================================
    // FILTER MENU BY CATEGORY
    // ============================================================

    filterMenuByCategory(category) {
        const groups = document.querySelectorAll(".menu-group");
        groups.forEach(group => {
            if (group.dataset.category === category) {
                group.style.display = "block";
            } else {
                group.style.display = "none";
            }
        });
    },

    // ============================================================
    // RENDER SINGLE MENU ITEM
    // ============================================================

    renderMenuItem(item) {

        const hasOptions = item.options && item.options.length > 0;

        const optionsHtml = hasOptions ?
            item.options.map(opt => `
                <span class="option-chip has-price">
                    ${opt.optionAname || opt.optionEname || "Option"}
                    ${opt.extraPrice > 0 ? `+${opt.extraPrice} EGP` : ''}
                </span>
            `).join('') :
            '';

        return `
            <div class="menu-item-card" data-item-id="${item.id}">
                <div class="menu-item-img">
                    <img src="${item.imageUrl || '/images/no-image.png'}" 
                         alt="${item.menuItemAname || item.menuItemEname || 'Item'}" 
                         onerror="this.src='/images/no-image.png'" />
                </div>
                <div class="menu-item-info">
                    <div class="menu-item-name">
                        ${item.menuItemAname || item.menuItemEname || "Item"}
                    </div>
                    ${hasOptions ? `<div class="menu-item-options">${optionsHtml}</div>` : ''}
                </div>
                <div class="menu-item-footer">
                    <div class="item-price">${item.price || 0} EGP</div>
                    <button class="add-btn" data-item-id="${item.id}">
                        <i class="fa-solid fa-plus"></i> Add
                    </button>
                </div>
            </div>
        `;
    },

    // ============================================================
    // RENDER REVIEWS
    // ============================================================

    renderReviews(restaurant) {

        const reviews = restaurant.reviews || [];
        const avgRating = restaurant.averageRating || restaurant.rating || 0;
        const totalRatings = restaurant.totalRatings || 0;

        const badge = document.getElementById("reviewCountBadge");
        if (badge) {
            badge.textContent = reviews.length;
        }

        const avgNum = document.getElementById("avgRatingNum");
        if (avgNum) {
            avgNum.textContent = avgRating.toFixed(1);
        }

        const avgStars = document.getElementById("avgStars");
        if (avgStars) {
            avgStars.innerHTML = this.renderStars(avgRating);
        }

        const totalEl = document.getElementById("totalRatings");
        if (totalEl) {
            totalEl.textContent = `${totalRatings} reviews`;
        }

        this.renderRatingBars(reviews);

        const container = document.getElementById("reviewsList");
        if (!container) return;

        if (!reviews || reviews.length === 0) {
            container.innerHTML = `
                <div style="text-align:center;padding:30px;color:var(--text-light);">
                    <p>No reviews yet</p>
                </div>
            `;
            return;
        }

        container.innerHTML = reviews.slice(0, 5).map(review => `
            <div class="review-card">
                <div class="review-header">
                    <div class="review-stars">
                        ${this.renderStars(review.value || 0)}
                    </div>
                </div>
                ${review.comment ? `<div class="review-comment">${review.comment}</div>` : ''}
            </div>
        `).join("");
    },

    // ============================================================
    // RENDER RATING BARS
    // ============================================================

    renderRatingBars(reviews) {

        const container = document.getElementById("ratingBars");
        if (!container) return;

        if (!reviews || reviews.length === 0) {
            container.innerHTML = "";
            return;
        }

        const distribution = { 5: 0, 4: 0, 3: 0, 2: 0, 1: 0 };
        reviews.forEach(r => {
            const val = Math.round(r.value || 0);
            if (val >= 1 && val <= 5) {
                distribution[val]++;
            }
        });

        const maxCount = Math.max(...Object.values(distribution), 1);

        container.innerHTML = [5, 4, 3, 2, 1].map(star => {
            const count = distribution[star] || 0;
            const percentage = (count / maxCount) * 100;

            return `
                <div class="bar-row">
                    <span class="bar-label">
                        ${star} <i class="fa-solid fa-star"></i>
                    </span>
                    <div class="bar-track">
                        <div class="bar-fill" style="width:${percentage}%;"></div>
                    </div>
                    <span class="bar-count">${count}</span>
                </div>
            `;
        }).join("");
    },

    // ============================================================
    // LOAD CART
    // ============================================================

    loadCart() {
        this.state.cartItems = CartService.getCart();
        this.checkCartRestaurantRule();
    },

    // ============================================================
    // CHECK CART RESTAURANT RULE 🔥
    // ============================================================

    checkCartRestaurantRule() {

        const cart = this.state.cartItems;

        if (cart.length === 0) {
            this.state.isCartFromSameRestaurant = true;
            return;
        }

        const cartRestaurantId = cart[0].restaurantId;

        if (cartRestaurantId && cartRestaurantId !== this.state.restaurantId) {
            this.state.isCartFromSameRestaurant = false;
            this.showToast("⚠️ Your cart has items from another restaurant. Clear cart to order here.", "warning");
        } else {
            this.state.isCartFromSameRestaurant = true;
        }
    },

    // ============================================================
    // UPDATE CART UI
    // ============================================================

    updateCartUI() {

        const cart = CartService.getCart();
        const count = CartService.count();
        const total = CartService.getTotal();

        const countEl = document.getElementById("cartCount");
        if (countEl) {
            countEl.textContent = count;
        }

        const contentEl = document.getElementById("cartContent");
        const summaryEl = document.getElementById("cartSummaryWrap");

        if (!contentEl) return;

        if (cart.length === 0) {
            contentEl.innerHTML = `
                <div class="cart-empty">
                    <i class="fa-solid fa-bag-shopping"></i>
                    <p>Your cart is empty.<br>Add items from the menu!</p>
                </div>
            `;
            if (summaryEl) summaryEl.style.display = "none";
            return;
        }

        contentEl.innerHTML = `
            <div class="cart-items">
                ${cart.map(item => `
                    <div class="cart-item">
                        <div class="cart-item-info">
                            <div class="cart-item-name">${item.name}</div>
                            ${item.options && item.options.length > 0 ?
                `<div class="cart-item-opts">${item.options.map(o => o.extraPrice > 0 ? `+${o.extraPrice} EGP` : '').filter(Boolean).join(', ')}</div>` :
                ''}
                        </div>
                        <div class="cart-item-price">${(item.price * item.quantity).toFixed(2)} EGP</div>
                        <div class="qty-control">
                            <button class="qty-btn" data-item-id="${item.id}" data-action="decrease">−</button>
                            <span class="qty-num">${item.quantity}</span>
                            <button class="qty-btn" data-item-id="${item.id}" data-action="increase">+</button>
                        </div>
                    </div>
                `).join('')}
            </div>
        `;

        const subtotal = total;
        const deliveryFee = subtotal > 200 ? 0 : 30;
        const finalTotal = subtotal + deliveryFee;

        document.getElementById("subtotalVal").textContent = `${subtotal.toFixed(2)} EGP`;
        document.getElementById("deliveryFeeVal").textContent = `${deliveryFee.toFixed(2)} EGP`;
        document.getElementById("totalVal").textContent = `${finalTotal.toFixed(2)} EGP`;

        if (summaryEl) summaryEl.style.display = "block";
    },

    // ============================================================
    // UPDATE CART QUANTITY
    // ============================================================

    updateCartQuantity(itemId, delta) {

        const cart = CartService.getCart();
        const item = cart.find(x => x.id === itemId);

        if (!item) return;

        const newQty = item.quantity + delta;

        if (newQty < 1) {
            CartService.remove(itemId);
        } else {
            CartService.updateQty(itemId, newQty);
        }

        this.loadCart();
        this.updateCartUI();
    },

    // ============================================================
    // ADD ITEM DIRECTLY (بدون Options) 🔥 (جديد)
    // ============================================================

    async addItemDirectly(item) {
        const cart = CartService.getCart();

        if (cart.length > 0 && cart[0].restaurantId !== this.state.restaurantId) {
            this.showToast("⚠️ Clear your cart first to order from this restaurant", "warning");
            return;
        }

        const cartItem = {
            id: item.id,
            name: item.menuItemAname || item.menuItemEname || "Item",
            price: item.price || 0,
            quantity: 1,
            restaurantId: this.state.restaurantId,
            options: []
        };

        const result = CartService.add(cartItem);

        if (result.success) {
            this.showToast(`✅ Added ${cartItem.name} to cart!`, "success");
            this.loadCart();
            this.updateCartUI();

            // 🔥 حفظ الكارت في قاعدة البيانات
            try {
                await CartService.saveCartToBackend();
                console.log("✅ Cart saved to backend successfully");
            } catch (error) {
                console.error("❌ Failed to save cart to backend:", error);
            }
        } else {
            this.showToast(result.message || "❌ Failed to add item", "error");
        }
    },

    // ============================================================
    // OPEN MODAL 🔥 (المعدل مع debug)
    // ============================================================

    openModal(itemId) {

        console.log("🔍 openModal called with:", itemId);

        const item = this.state.menuItems.find(i => i.id === itemId);

        if (!item) {
            console.error("❌ Item not found:", itemId);
            this.showToast("❌ Item not found", "error");
            return;
        }

        // 🔥 جديد: لو مفيش Options، أضف مباشرة
        if (!item.options || item.options.length === 0) {
            this.addItemDirectly(item);
            return;
        }

        console.log("✅ Item found:", item);

        if (!this.state.isCartFromSameRestaurant && CartService.count() > 0) {
            this.showToast("⚠️ Clear your cart first to add items from this restaurant", "warning");
            return;
        }

        this.state.currentItem = item;
        this.state.selectedOptions = [];
        this.state.quantity = 1;

        // Populate modal
        document.getElementById("modalName").textContent = item.menuItemAname || item.menuItemEname || "Item";
        document.getElementById("modalPrice").textContent = `${item.price || 0} EGP`;
        document.getElementById("modalImg").src = item.imageUrl || "/images/no-image.png";
        document.getElementById("modalQty").textContent = "1";

        const optsWrap = document.getElementById("modalOptsWrap");

        if (item.options && item.options.length > 0) {
            optsWrap.innerHTML = `
                <div class="modal-opts-title">Choose Options:</div>
                <div class="modal-opts">
                    ${item.options.map(opt => `
                        <label class="modal-opt" data-option-id="${opt.id}">
                            <div class="modal-opt-left">
                                <input type="checkbox" 
                                       data-option-id="${opt.id}" 
                                       data-extra-price="${opt.extraPrice || 0}"
                                       onchange="RestaurantDetailsPage.toggleOption(this)" />
                                ${opt.optionAname || opt.optionEname || "Option"}
                            </div>
                            ${opt.extraPrice > 0 ?
                    `<span class="modal-opt-price">+${opt.extraPrice} EGP</span>` :
                    ''}
                        </label>
                    `).join('')}
                </div>
            `;
        } else {
            optsWrap.innerHTML = `
                <p style="color:var(--text-light);margin-top:12px;">No options available</p>
            `;
        }

        this.updateModalTotal();

        // 🔥 SHOW MODAL - THE FIX
        const overlay = document.getElementById("modalOverlay");
        console.log("📦 Overlay before:", overlay.className);
        overlay.style.display = "flex"; // Force display
        overlay.classList.add("open");
        console.log("📦 Overlay after:", overlay.className);

        // 🔥 Force show modal content
        document.getElementById("modalBox").style.display = "block";
    },

    // ============================================================
    // TOGGLE OPTION
    // ============================================================

    toggleOption(checkbox) {

        const optionId = checkbox.dataset.optionId;
        const extraPrice = parseFloat(checkbox.dataset.extraPrice) || 0;

        if (checkbox.checked) {
            this.state.selectedOptions.push({ id: optionId, extraPrice });
        } else {
            this.state.selectedOptions = this.state.selectedOptions.filter(o => o.id !== optionId);
        }

        this.updateModalTotal();
    },

    // ============================================================
    // UPDATE MODAL TOTAL
    // ============================================================

    updateModalTotal() {

        const item = this.state.currentItem;
        if (!item) return;

        // ✅ حساب السعر الأساسي + أسعار الخيارات
        const basePrice = item.price || 0;
        const extrasPrice = this.state.selectedOptions.reduce((sum, o) => sum + (o.extraPrice || 0), 0);
        const totalPrice = (basePrice + extrasPrice) * this.state.quantity;

        document.getElementById("modalTotal").textContent = `${totalPrice.toFixed(2)} EGP`;
    },

    // ============================================================
    // ADD TO CART FROM MODAL 🔥 (المعدل)
    // ============================================================

    async addToCartFromModal() {

        const item = this.state.currentItem;
        if (!item) return;

        // 🔥 جديد: تأكد من اختيار Options
        if (item.options && item.options.length > 0 && this.state.selectedOptions.length === 0) {
            this.showToast("⚠️ Please select at least one option", "warning");
            return;
        }

        const cart = CartService.getCart();

        if (cart.length > 0 && cart[0].restaurantId !== this.state.restaurantId) {
            this.showToast("⚠️ Clear your cart first to order from this restaurant", "warning");
            this.closeModal();
            return;
        }

        // ✅ حساب السعر النهائي للمنتج (سعر المنتج + أسعار الخيارات)
        const basePrice = item.price || 0;
        const extrasPrice = this.state.selectedOptions.reduce((sum, o) => sum + (o.extraPrice || 0), 0);
        const finalPrice = basePrice + extrasPrice;

        const cartItem = {
            id: item.id,
            name: item.menuItemAname || item.menuItemEname || "Item",
            price: finalPrice, // ✅ السعر شامل الخيارات
            quantity: this.state.quantity,
            restaurantId: this.state.restaurantId,
            options: this.state.selectedOptions.map(o => ({
                id: o.id,
                extraPrice: o.extraPrice || 0
            }))
        };

        const result = CartService.add(cartItem);

        if (result.success) {
            this.showToast(`✅ Added ${cartItem.name} to cart!`, "success");
            this.loadCart();
            this.updateCartUI();
            this.closeModal();

            // 🔥 جديد: حفظ الكارت في قاعدة البيانات
            try {
                await CartService.saveCartToBackend();
                console.log("✅ Cart saved to backend successfully");
            } catch (error) {
                console.error("❌ Failed to save cart to backend:", error);
            }
        } else {
            this.showToast(result.message || "❌ Failed to add item", "error");
        }
    },

    // ============================================================
    // CLOSE MODAL
    // ============================================================

    closeModal() {
        const overlay = document.getElementById("modalOverlay");
        overlay.classList.remove("open");
        overlay.style.display = "none";
        this.state.currentItem = null;
        this.state.selectedOptions = [];
        this.state.quantity = 1;
    },

    // ============================================================
    // TOAST
    // ============================================================

    showToast(message, type = "info") {

        const toast = document.getElementById("toast");
        const toastMsg = document.getElementById("toastMsg");

        if (!toast || !toastMsg) {
            alert(message);
            return;
        }

        toastMsg.textContent = message;

        const icon = toast.querySelector("i");
        if (icon) {
            if (type === "success") {
                icon.className = "fa-solid fa-check-circle";
                icon.style.color = "#22c55e";
            } else if (type === "warning") {
                icon.className = "fa-solid fa-triangle-exclamation";
                icon.style.color = "#f59e0b";
            } else if (type === "error") {
                icon.className = "fa-solid fa-circle-xmark";
                icon.style.color = "#ef4444";
            } else {
                icon.className = "fa-solid fa-info-circle";
                icon.style.color = "#ff9f0d";
            }
        }

        toast.classList.add("show");

        clearTimeout(this.toastTimeout);
        this.toastTimeout = setTimeout(() => {
            toast.classList.remove("show");
        }, 3000);
    },

    showError(message) {
        this.showToast(message, "error");
    },

    // ============================================================
    // BIND EVENTS 🔥
    // ============================================================

    bindEvents() {

        // 1️⃣ Menu item Add buttons
        document.addEventListener("click", (e) => {
            const btn = e.target.closest(".add-btn");
            if (btn) {
                e.stopPropagation();
                const itemId = btn.dataset.itemId;
                if (itemId) {
                    console.log("🟢 Add button clicked:", itemId);
                    this.openModal(itemId);
                }
            }
        });

        // 2️⃣ Menu item card click
        document.addEventListener("click", (e) => {
            const card = e.target.closest(".menu-item-card");
            if (card && !e.target.closest(".add-btn")) {
                const itemId = card.dataset.itemId;
                if (itemId) {
                    console.log("🟢 Card clicked:", itemId);
                    this.openModal(itemId);
                }
            }
        });

        // 3️⃣ Modal close
        document.getElementById("modalClose")?.addEventListener("click", () => this.closeModal());

        // 4️⃣ Modal overlay click
        document.getElementById("modalOverlay")?.addEventListener("click", (e) => {
            if (e.target === e.currentTarget) {
                this.closeModal();
            }
        });

        // 5️⃣ Modal quantity controls
        document.getElementById("modalDecBtn")?.addEventListener("click", () => {
            if (this.state.quantity > 1) {
                this.state.quantity--;
                document.getElementById("modalQty").textContent = this.state.quantity;
                this.updateModalTotal();
            }
        });

        document.getElementById("modalIncBtn")?.addEventListener("click", () => {
            this.state.quantity++;
            document.getElementById("modalQty").textContent = this.state.quantity;
            this.updateModalTotal();
        });

        // 6️⃣ Modal add to cart
        document.getElementById("modalAddBtn")?.addEventListener("click", () => {
            this.addToCartFromModal();
        });

        // 7️⃣ Checkout button
        document.getElementById("checkoutBtn")?.addEventListener("click", () => {
            const cart = CartService.getCart();
            if (cart.length === 0) {
                this.showToast("🛒 Your cart is empty", "warning");
                return;
            }
            window.location.href = "/checkout";
        });

        // 8️⃣ Keyboard: ESC
        document.addEventListener("keydown", (e) => {
            if (e.key === "Escape") {
                this.closeModal();
            }
        });

        // 9️⃣ Cart quantity buttons
        document.addEventListener("click", (e) => {
            const btn = e.target.closest(".qty-btn");
            if (!btn) return;

            const itemId = btn.dataset.itemId;
            if (!itemId) return;

            const action = btn.dataset.action;
            if (action === "decrease") {
                this.updateCartQuantity(itemId, -1);
            } else if (action === "increase") {
                this.updateCartQuantity(itemId, 1);
            }
        });

        console.log("✅ All events bound!");
    }
};

// ============================================================
// INIT
// ============================================================

document.addEventListener("DOMContentLoaded", () => {
    RestaurantDetailsPage.init();
});

window.RestaurantDetailsPage = RestaurantDetailsPage;