const CONSTANTS = {

    // =========================
    // HTTP STATUS CODES
    // =========================
    HTTP_STATUS: {
        OK: 200,
        CREATED: 201,
        BAD_REQUEST: 400,
        UNAUTHORIZED: 401,
        FORBIDDEN: 403,
        NOT_FOUND: 404,
        SERVER_ERROR: 500
    },

    // =========================
    // ORDER STATUS (Backend Sync)
    // =========================
    ORDER_STATUS: {
        PENDING: 0,
        ACCEPTED: 1,
        PREPARING: 2,
        OUT_FOR_DELIVERY: 3,
        DELIVERED: 4,
        CANCELLED: 5
    },

    ORDER_STATUS_TEXT: {
        0: "Pending",
        1: "Accepted",
        2: "Preparing",
        3: "Out for Delivery",
        4: "Delivered",
        5: "Cancelled"
    },

    // =========================
    // PAYMENT METHODS
    // =========================
    PAYMENT_METHODS: {
        CASH: "CASH",
        ONLINE: "ONLINE"
    },

    // =========================
    // API ENDPOINTS
    // =========================
    API: {
        AUTH: "/api/auth",

        // تمت إضافة الـ Category هنا لتوحيد المسارات
        CATEGORY: {
            BASE: "/api/Category",
            GET_ALL_WITH_IMAGES: "/api/Category/GetAllWithImages"
        },

        MENU_ITEM: {
            BASE: "/api/MenuItem",
            BY_CATEGORY: "/api/MenuItem/GetByCategory" // مجهز للفلترة اللي هنعملها
        },

        RESTAURANT: {
            BASE: "/api/Restaurant",
            NEARBY: "/api/Restaurant/nearby"
        },

        ADDRESS: {
            BASE: "/api/Address"
        },

        ORDER: {
            BASE: "/api/Order"
        },

        CART: {
            BASE: "/api/Cart"
        }
    },

    // =========================
    // APP SETTINGS
    // =========================
    APP: {
        DEFAULT_PAGE_SIZE: 10,
        MAX_PAGE_SIZE: 50,
        DEFAULT_RADIUS_KM: 50
    },

    // =========================
    // UI CONFIGURATION
    // =========================
    UI_CONFIG: {
        CAROUSEL_INTERVAL: 10000,
        DEFAULT_IMAGE_PLACEHOLDER: "/images/placeholder.png"
    },

    // =========================
    // CACHE KEYS (Future proof)
    // =========================
    CACHE_KEYS: {
        USER: "user",
        CART: "cart",
        TOKEN: "AccessToken"
    }
};