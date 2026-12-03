"use strict";
var Payment;
(function (Payment) {
    let COD;
    (function (COD) {
        function makePayment(orderId, customerId, amount) {
            return `Customer ID ${customerId} has paid Cash Amount of INR ${amount} 
            for and order Id - ${orderId}!`;
        }
        COD.makePayment = makePayment;
    })(COD = Payment.COD || (Payment.COD = {}));
    let Wallet;
    (function (Wallet) {
        function makePayment(orderId, customerId, amount, walletName) {
            return `Customer ID ${customerId} has paid Cash Amount of INR ${amount} 
            for and order Id - ${orderId} using wallet ${walletName}!`;
        }
        Wallet.makePayment = makePayment;
    })(Wallet = Payment.Wallet || (Payment.Wallet = {}));
})(Payment || (Payment = {}));
console.log(Payment.COD.makePayment(2322, 1000, 1200));
console.log(Payment.Wallet.makePayment(2322, 1000, 1200, ""));
//# sourceMappingURL=payments.js.map