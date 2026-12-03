let currentPaymentOption = 'Razorpay';

function setPaymentOption(opt) {
    currentPaymentOption = opt;
    document.getElementById('selectedPaymentMethod').value = opt;
    const btn = document.getElementById('btnPlaceOrder');
    if (opt === 'Cash on Delivery') {
        btn.innerHTML = '<i class="bi bi-cash-coin"></i> Place Order (Cash on Delivery)';
    } else {
        btn.innerHTML = '<i class="bi bi-shield-lock-fill"></i> Pay ₹' + btn.dataset.total + ' & Place Order';
    }
}

async function handleBuyNow() {
    const form = document.getElementById('checkoutOrderForm');
    if (!form.checkValidity()) {
        form.reportValidity();
        return;
    }

    if (currentPaymentOption === 'Cash on Delivery') {
        form.submit();
        return;
    }

    if (typeof Razorpay === 'undefined') {
        alert('Razorpay failed to load. Check your internet connection and try again.');
        return;
    }

    const btn = document.getElementById('btnPlaceOrder');
    const orderUrl = btn.dataset.orderUrl;
    btn.disabled = true;

    try {
        const token = form.querySelector('input[name="__RequestVerificationToken"]').value;

        const res = await fetch(orderUrl, {
            method: 'POST',
            headers: { 'RequestVerificationToken': token }
        });

        if (!res.ok) {
            const text = await res.text();
            console.error('CreateRazorpayOrder failed', res.status, text);
            alert('Could not start payment (HTTP ' + res.status + '): ' + text);
            btn.disabled = false;
            return;
        }

        const order = await res.json();

        const rzp = new Razorpay({
            key: order.key,
            amount: order.amount,
            currency: order.currency,
            order_id: order.orderId,
            name: 'SoleStride Footwear',
            description: 'Order Payment',
            handler: function (response) {
                document.getElementById('rzp_payment_id').value = response.razorpay_payment_id;
                document.getElementById('rzp_order_id').value = response.razorpay_order_id;
                document.getElementById('rzp_signature').value = response.razorpay_signature;
                form.submit();
            },
            modal: {
                ondismiss: function () { btn.disabled = false; }
            },
            prefill: {
                name: document.getElementById('ContactName').value,
                email: document.getElementById('Email').value,
                contact: document.getElementById('Phone').value
            },
            theme: { color: '#ff5722' }
        });

        rzp.on('payment.failed', function (resp) {
            alert('Payment failed: ' + resp.error.description);
            btn.disabled = false;
        });

        rzp.open();
    } catch (e) {
        console.error(e);
        alert('Payment error: ' + e.message);
        btn.disabled = false;
    }
}