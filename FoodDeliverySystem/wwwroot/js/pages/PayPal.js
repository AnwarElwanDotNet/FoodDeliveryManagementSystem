/**
 * PayPal Integration Script
 * Handles PayPal payment buttons and transactions
 */

// ✅ Wait for DOM to be fully loaded
document.addEventListener('DOMContentLoaded', function () {
    initializePayPalButtons();
});

/**
 * ⚠️ مهم جدًا: عدّل الدالة دي عشان تجيب بيانات الأوردر الحقيقية
 * من صفحتك (من السلة / state / data attributes ... إلخ)
 * متسيبهاش أرقام ثابتة زي ما كانت قبل كده.
 *
 * مثال لو عندك container فيه data attributes:
 * <div id="paypal-button-container" data-order-id="..." data-amount="..."></div>
 */
function getOrderPayload() {
    const container = document.getElementById('paypal-button-container');

    // حاول تجيب البيانات من data attributes على الـ container
    const orderId = container?.dataset?.orderId;
    const amount = parseFloat(container?.dataset?.amount);

    // أو من متغيّر global لو عندك واحد بيتحط من السيرفر (Razor/Blade/PHP...)
    // مثال: window.currentOrder = { orderId: "...", amount: 149.99, items: [...] };
    if (window.currentOrder && window.currentOrder.orderId) {
        return window.currentOrder;
    }

    if (!orderId || isNaN(amount) || amount <= 0) {
        console.error('❌ Order data missing! Set window.currentOrder or data-order-id/data-amount on the container.');
        showMessage('❌ Order data is missing. Cannot proceed with payment.', 'error');
        return null;
    }

    return {
        orderId: orderId,
        amount: amount,
        currency: "USD",
        paymentMethod: "PayPal",
        items: [
            {
                name: "Shipping Service",
                description: "Delivery service for your order",
                price: amount,
                quantity: 1
            }
        ]
    };
}

function initializePayPalButtons() {
    // ✅ Check if PayPal SDK is loaded
    if (typeof window.paypal === 'undefined') {
        console.error('PayPal SDK not loaded!');
        showMessage('❌ PayPal SDK not loaded. Please refresh the page.', 'error');
        return;
    }

    // ✅ Check if container exists
    const container = document.getElementById('paypal-button-container');
    if (!container) {
        console.error('Container #paypal-button-container not found!');
        return;
    }

    // ✅ Clear container before rendering
    container.innerHTML = '';

    // ✅ Create PayPal buttons
    const paypalButtons = window.paypal.Buttons({
        style: {
            shape: "rect",
            layout: "vertical",
            color: "blue",
            label: "paypal",
            tagline: false,
            height: 45
        },

        // ✅ Create Order - Called when customer clicks the button
        async createOrder() {
            try {
                showMessage('⏳ Creating your order...', 'info');

                const payload = getOrderPayload();
                if (!payload) {
                    throw new Error('Missing order data. Please try again.');
                }

                console.log('📤 Sending create-order request:', payload);

                const res = await fetch(ApiClient.baseUrl + "/api/Payment/create-order", {
                    method: "POST",
                    headers: {
                        "Content-Type": "application/json",
                        "Accept": "application/json"
                    },
                    body: JSON.stringify(payload)
                });

                if (!res.ok) {
                    const text = await res.text();
                    console.error('❌ Create order error response:', text);

                    let errorMessage = `Server error (${res.status})`;
                    try {
                        const errorJson = JSON.parse(text);
                        if (errorJson.error) {
                            errorMessage = errorJson.error;
                        }
                    } catch (e) {
                        if (text && text.length < 200) {
                            errorMessage = text;
                        }
                    }

                    throw new Error(`Failed to create order: ${errorMessage}`);
                }

                const data = await res.json();
                console.log('✅ Create order response:', data);

                if (!data || !data.id) {
                    throw new Error(`Invalid response from server: ${JSON.stringify(data)}`);
                }

                showMessage('✅ Order created successfully!', 'success');
                return data.id;

            } catch (error) {
                console.error('❌ Error in createOrder:', error);
                showMessage(`❌ ${error.message}`, 'error');
                throw error;
            }
        },

        // ✅ On Approve - Called when customer approves the payment
        // 🔥 التعديل هنا: بنجيب بيانات السيستم والمبلغ ونبعتهم مع الـ PayPal Order ID للـ Backend
        async onApprove(data, actions) {
            try {
                console.log('📤 Payment approved by customer, PayPal order ID:', data.orderID);
                showMessage('⏳ Confirming payment with server...', 'info');

                // 👈 1. هنجيب الـ Payload عشان ناخد منه الـ systemOrderId والـ amount للسيستم بتاعنا
                const payload = getOrderPayload();
                if (!payload) {
                    throw new Error('بيانات الأوردر الداخلي غير متوفرة، لا يمكن إتمام عملية الـ Capture.');
                }

                // 👈 2. نبعت البيانات كاملة ومطابقة للـ CaptureOrderRequest DTO في الـ C#
                const res = await fetch(ApiClient.baseUrl + `/api/Payment/capture-order`, {
                    method: "POST",
                    headers: {
                        "Content-Type": "application/json",
                        "Accept": "application/json"
                    },
                    body: JSON.stringify({
                        orderId: data.orderID,               // رقم الأوردر من PayPal (string)
                        systemOrderId: payload.orderId,     // رقم أوردر السيستم (Guid)
                        amount: payload.amount              // المبلغ المراد حفظه في جدول الـ Payment
                    })
                });

                const text = await res.text();
                let result;
                try {
                    result = JSON.parse(text);
                } catch {
                    result = { raw: text };
                }

                if (!res.ok) {
                    console.error('❌ Server capture failed:', result);
                    throw new Error(result.error || result.raw || `Capture failed (${res.status})`);
                }

                console.log('✅ Payment captured and saved successfully on server:', result);

                showMessage(`✅ Transaction completed successfully!`, 'success');
                alert(`✅ Payment successful!`);

                // 👈 3. توجيه العميل بعد النجاح (اختياري وحسب رغبتك)
                // window.location.href = `/Order/Success?id=${payload.orderId}`;

                return result;

            } catch (error) {
                console.error('❌ Error in onApprove:', error);
                showMessage(`❌ ${error.message}`, 'error');
                alert(`❌ Payment failed: ${error.message}\n\nIf money was deducted, please contact support with your order details.`);
                throw error;
            }
        },

        // ✅ On Error - Called when an error occurs
        onError(err) {
            console.error('❌ PayPal Buttons Error:', err);

            let errorMessage = 'An unexpected error occurred. Please try again.';
            if (err && err.message) {
                errorMessage = err.message;
            }

            showMessage(`❌ ${errorMessage}`, 'error');
        },

        // ✅ On Cancel - Called when customer cancels
        onCancel(data) {
            console.log('⏸️ Payment cancelled by user:', data);
            showMessage('⏸️ Payment was cancelled. No charges were made.', 'warning');
        },

        // ✅ On Init - Called when buttons are initialized
        onInit(data, actions) {
            console.log('✅ PayPal buttons initialized:', data);
            showMessage('Ready to pay!', 'info');
        },

        // ✅ On Click - Called when button is clicked (before createOrder)
        onClick(data, actions) {
            console.log('🖱️ PayPal button clicked:', data);
            return actions.resolve();
        }
    });

    // ✅ Render the buttons
    try {
        paypalButtons.render(container);
        console.log('✅ PayPal buttons rendered successfully');
    } catch (error) {
        console.error('❌ Failed to render PayPal buttons:', error);
        showMessage('❌ Failed to load payment buttons. Please refresh the page.', 'error');
    }
}

// ✅ Helper function to show messages
function showMessage(message, type = 'info') {
    const messageElement = document.getElementById('result-message');
    if (!messageElement) {
        console.warn('Message element #result-message not found');
        return;
    }

    const colors = {
        info: '#0066cc',
        success: '#28a745',
        error: '#dc3545',
        warning: '#ffc107'
    };

    const color = colors[type] || colors.info;
    const formattedMessage = message.replace(/\n/g, '<br>');

    messageElement.innerHTML = `<span style="color: ${color}; font-weight: bold;">${formattedMessage}</span>`;
    messageElement.style.display = 'block';

    console.log(`📝 Message (${type}):`, message);
}

// ✅ Add global error handling for PayPal SDK
window.addEventListener('error', function (e) {
    if (e.target && e.target.tagName === 'SCRIPT' && e.target.src.includes('paypal')) {
        console.error('❌ PayPal SDK loading error:', e);
        showMessage('❌ Failed to load PayPal SDK. Please check your internet connection.', 'error');
    }
}, true);