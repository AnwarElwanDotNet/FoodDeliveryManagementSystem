const ApiClient = {

    baseUrl: "https://localhost:7134",

    // ======================
    // TOKEN (زي القديم - COOKIE)
    // ======================

    getToken() {
        return AppHelper.getCookie("AccessToken");
    },

    setToken(token) {
        if (token) {
            document.cookie = `AccessToken=${token}; path=/`;
        }
    },

    clearToken() {
        document.cookie = "AccessToken=; expires=Thu, 01 Jan 1970 00:00:00 UTC; path=/;";
    },

    // ======================
    // GET
    // ======================

    get(url, useAuth = true) {
        return new Promise((resolve, reject) => {

            const accessToken = this.getToken();

            const headers = useAuth && accessToken
                ? { 'Authorization': 'Bearer ' + accessToken }
                : {};

            $.ajax({
                url: this.baseUrl + url,
                type: 'GET',
                contentType: 'application/json',
                headers: headers,
                success: (data) => resolve(data),
                error: (xhr) => {

                    if (useAuth && xhr.status === 401) {

                        this.refreshToken(() => {
                            this.get(url, useAuth).then(resolve).catch(reject);
                        }, reject);

                    } else {
                        reject(xhr);
                    }
                }
            });
        });
    },

    // ======================
    // POST
    // ======================

    post(url, data, onSuccess, onError, useAuth = true) {

        const accessToken = this.getToken();

        const headers = useAuth && accessToken
            ? { 'Authorization': 'Bearer ' + accessToken }
            : {};

        $.ajax({
            url: this.baseUrl + url,
            type: 'POST',
            contentType: 'application/json',
            data: JSON.stringify(data),
            headers: headers,
            xhrFields: {
                withCredentials: true
            },
            success: onSuccess,
            error: (xhr) => {

                if (useAuth && xhr.status === 401) {

                    this.refreshToken(() => {
                        this.post(url, data, onSuccess, onError, useAuth);
                    }, onError);

                } else if (onError) {
                    onError(xhr);
                }
            }
        });
    },

    // ======================
    // PUT
    // ======================

    put(url, data, onSuccess, onError, useAuth = true) {

        const accessToken = this.getToken();

        const headers = useAuth && accessToken
            ? { 'Authorization': 'Bearer ' + accessToken }
            : {};

        $.ajax({
            url: this.baseUrl + url,
            type: 'PUT',
            contentType: 'application/json',
            data: JSON.stringify(data),
            headers: headers,
            xhrFields: {
                withCredentials: true
            },
            success: onSuccess,
            error: (xhr) => {

                if (useAuth && xhr.status === 401) {

                    this.refreshToken(() => {
                        this.put(url, data, onSuccess, onError, useAuth);
                    }, onError);

                } else if (onError) {
                    onError(xhr);
                }
            }
        });
    },

    // ======================
    // PATCH 🔥 (جديد)
    // ======================

    patch(url, data, onSuccess, onError, useAuth = true) {

        const accessToken = this.getToken();

        const headers = useAuth && accessToken
            ? { 'Authorization': 'Bearer ' + accessToken }
            : {};

        $.ajax({
            url: this.baseUrl + url,
            type: 'PATCH',
            contentType: 'application/json',
            data: JSON.stringify(data),
            headers: headers,
            xhrFields: {
                withCredentials: true
            },
            success: onSuccess,
            error: (xhr) => {

                if (useAuth && xhr.status === 401) {

                    this.refreshToken(() => {
                        this.patch(url, data, onSuccess, onError, useAuth);
                    }, onError);

                } else if (onError) {
                    onError(xhr);
                }
            }
        });
    },

    // ======================
    // DELETE
    // ======================

    delete(url, onSuccess, onError, useAuth = true) {

        const accessToken = this.getToken();

        const headers = useAuth && accessToken
            ? { 'Authorization': 'Bearer ' + accessToken }
            : {};

        $.ajax({
            url: this.baseUrl + url,
            type: 'DELETE',
            contentType: 'application/json',
            headers: headers,
            xhrFields: {
                withCredentials: true
            },
            success: onSuccess,
            error: (xhr) => {

                if (useAuth && xhr.status === 401) {

                    this.refreshToken(() => {
                        this.delete(url, onSuccess, onError, useAuth);
                    }, onError);

                } else if (onError) {
                    onError(xhr);
                }
            }
        });
    },

    // ======================
    // REFRESH TOKEN (زي القديم)
    // ======================

    refreshToken(onSuccess, onFailure) {

        $.ajax({
            url: this.baseUrl + '/api/auth/RefreshAccessToken',
            type: 'POST',
            contentType: 'application/json',
            xhrFields: {
                withCredentials: true
            },
            success: (response) => {

                if (response && response.accessToken) {

                    document.cookie = `AccessToken=${response.accessToken}; path=/`;

                    if (onSuccess) onSuccess();

                } else {
                    if (onFailure) onFailure({ message: 'Token refresh failed.' });
                }
            },
            error: (err) => {
                if (onFailure) onFailure(err);
            }
        });
    }
};

window.ApiClient = ApiClient;