"use strict";
var Sales;
(function (Sales) {
    let ExternalSales;
    (function (ExternalSales) {
        function calculateProfit(sellingPrice, costPrice, gst) {
            let netSales = sellingPrice / (1 + gst / 100);
            let profit = netSales - costPrice;
            return `External Sales Net Profit: \u20B9${profit.toFixed(2)}`;
        }
        ExternalSales.calculateProfit = calculateProfit;
    })(ExternalSales = Sales.ExternalSales || (Sales.ExternalSales = {}));
    let InternalSales;
    (function (InternalSales) {
        function calculateProfit(sellingPrice, costPrice) {
            let profit = sellingPrice - costPrice;
            return `Internal Sales Net Profit: \u20B9${profit.toFixed(2)}`;
        }
        InternalSales.calculateProfit = calculateProfit;
    })(InternalSales = Sales.InternalSales || (Sales.InternalSales = {}));
})(Sales || (Sales = {}));
console.log(Sales.ExternalSales.calculateProfit(10000, 8000, 18));
console.log(Sales.InternalSales.calculateProfit(10000, 8000));
//# sourceMappingURL=sales.js.map