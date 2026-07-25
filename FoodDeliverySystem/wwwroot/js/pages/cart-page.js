const CartPage = {

    init() {
        this.render();
        this.bindEvents();
        this.updateBadge();
    },

    // ============================================================
    // RENDER CART ITEMS
    // ============================================================

    render() {
        // 🔥 الحل الجذري: لو في طلب قوي بمسح السلة
        if (sessionStorage.getItem('forceClearCart') === 'true') {
            localStorage.removeItem('cart');
            sessionStorage.removeItem('cart');
            sessionStorage.removeItem('cartCleared');
            sessionStorage.removeItem('pendingOrderId');
            sessionStorage.removeItem('pendingOrderTotal');
            sessionStorage.removeItem('forceClearCart');
            sessionStorage.removeItem('orderConfirmed');

            console.log("🗑️ 🗑️ 🗑️ Cart FORCEFULLY cleared from ALL storage!");

            window.location.reload();
            return;
        }

        const cart = CartService.getCart();
        const container = document.getElementById('cartContainer');
        const itemsBadge = document.getElementById('cartItemsBadge');
        const checkoutBtn = document.getElementById('checkoutBtn');
        const clearBtn = document.getElementById('clearCartBtn');
        const summaryContainer = document.getElementById('summaryItemsContainer');

        if (!container) return;

        // ===== EMPTY STATE =====
        if (cart.length === 0) {
            container.innerHTML = `
                <div class="text-center py-5">
                    <i class="fas fa-shopping-bag fa-4x text-muted mb-4"></i>
                    <h4 class="fw-bold">Your cart is empty</h4>
                    <p class="text-muted">Looks like you haven't added any items yet.</p>
                    <a href="/" class="btn btn-warning mt-3 px-5 py-2 fw-bold">
                        <i class="fas fa-utensils me-2"></i> Browse Restaurants
                    </a>
                </div>
            `;
            if (itemsBadge) itemsBadge.textContent = '0 items';
            if (checkoutBtn) checkoutBtn.disabled = true;
            if (clearBtn) clearBtn.style.display = 'none';
            if (summaryContainer) summaryContainer.innerHTML = '';
            this.updateSummary([]);
            return;
        }

        // ===== UPDATE UI =====
        if (itemsBadge) itemsBadge.textContent = `${cart.length} items`;
        if (checkoutBtn) checkoutBtn.disabled = false;
        if (clearBtn) clearBtn.style.display = 'block';

        // ===== RENDER CART ITEMS =====
        container.innerHTML = cart.map(item => `
            <div class="card border-0 shadow-sm rounded-4 mb-3 cart-item-card" data-id="${item.id}">
                <div class="card-body p-4 d-flex align-items-center gap-4 flex-wrap flex-lg-nowrap">

                    <!-- Image / Icon -->
                    <div class="flex-shrink-0 bg-light rounded-3 d-flex align-items-center justify-content-center" style="width: 64px; height: 64px;">
                        <i class="fas fa-utensils fa-2x text-warning"></i>
                    </div>

                    <!-- Info -->
                    <div class="flex-grow-1 min-w-0">
                        <h5 class="fw-bold mb-1 text-truncate">${item.name}</h5>
                        <div class="text-muted small">${item.price} EGP</div>
                        ${item.options && item.options.length > 0 ?
                `<div class="text-muted small">${item.options.map(o => o.extraPrice > 0 ? `+${o.extraPrice} EGP` : '').filter(Boolean).join(', ')}</div>` :
                ''}
                    </div>

                    <!-- Quantity Controls -->
                    <div class="d-flex align-items-center gap-2">
                        <div class="d-flex align-items-center border rounded-3 overflow-hidden">
                            <button class="btn btn-sm btn-outline-secondary border-0 qty-btn" data-id="${item.id}" data-action="decrease">−</button>
                            <span class="px-3 fw-bold" style="min-width: 30px; text-align: center;">${item.quantity}</span>
                            <button class="btn btn-sm btn-outline-secondary border-0 qty-btn" data-id="${item.id}" data-action="increase">+</button>
                        </div>
                        <button class="btn btn-sm btn-outline-danger border-0 remove-btn" data-id="${item.id}">
                            <i class="fas fa-trash-alt"></i>
                        </button>
                    </div>

                    <!-- Item Total -->
                    <div class="fw-bold text-warning text-end" style="min-width: 80px;">
                        ${(item.price * item.quantity).toFixed(2)} EGP
                    </div>

                </div>
            </div>
        `).join('');

        // ===== RENDER SUMMARY PREVIEW =====
        if (summaryContainer) {
            summaryContainer.innerHTML = cart.map(item => `
                <div class="d-flex justify-content-between small mb-1">
                    <span class="text-truncate" style="max-width: 140px;">${item.name} × ${item.quantity}</span>
                    <span class="fw-semibold">${(item.price * item.quantity).toFixed(2)} EGP</span>
                </div>
            `).join('');
        }

        this.updateSummary(cart);
        this.updateBadge();
    },

    // ============================================================
    // UPDATE SUMMARY TOTALS
    // ============================================================

    updateSummary(cart) {
        const subtotal = CartService.getTotal();
        const deliveryFee = subtotal > 200 ? 0 : 30;
        const total = subtotal + deliveryFee;

        document.getElementById('subtotalAmount').textContent = `${subtotal.toFixed(2)} EGP`;
        document.getElementById('deliveryFeeAmount').textContent = `${deliveryFee.toFixed(2)} EGP`;
        document.getElementById('totalAmount').textContent = `${total.toFixed(2)} EGP`;
    },

    // ============================================================
    // UPDATE NAVBAR BADGE
    // ============================================================

    updateBadge() {
        const count = CartService.count();
        const badge = document.getElementById('cartBadge');
        if (badge) badge.textContent = count;
    },

    // ============================================================
    // BIND EVENTS
    // ============================================================

    bindEvents() {

        // 1️⃣ Quantity buttons (Event Delegation)
        document.addEventListener('click', (e) => {
            const btn = e.target.closest('.qty-btn');
            if (!btn) return;

            const id = btn.dataset.id;
            const action = btn.dataset.action;
            const cart = CartService.getCart();
            const item = cart.find(x => x.id === id);
            if (!item) return;

            if (action === 'decrease') {
                CartService.updateQty(id, item.quantity - 1);
            } else if (action === 'increase') {
                CartService.updateQty(id, item.quantity + 1);
            }

            this.render();
        });

        // 2️⃣ Remove buttons (Event Delegation)
        document.addEventListener('click', (e) => {
            const btn = e.target.closest('.remove-btn');
            if (!btn) return;

            const id = btn.dataset.id;
            CartService.remove(id);
            this.render();
        });

        // 3️⃣ Clear All button
        document.getElementById('clearCartBtn')?.addEventListener('click', () => {
            if (confirm('Are you sure you want to clear your cart?')) {
                CartService.clear();
                this.render();
            }
        });

        // 4️⃣ Checkout button
        document.getElementById('checkoutBtn')?.addEventListener('click', () => {
            this.checkout();
        });
    },

    // ============================================================
    // CHECKOUT 🔥 (نفس الـ Checkout بتاع الـ Details)
    // ============================================================

    async checkout() {
        const cart = CartService.getCart();

        if (cart.length === 0) {
            alert('Your cart is empty');
            return;
        }

        // 🔥 يروح لنفس صفحة الـ Checkout
        window.location.href = '/checkout';
    }
};

// ============================================================
// INIT
// ============================================================

document.addEventListener('DOMContentLoaded', () => {
    CartPage.init();
});