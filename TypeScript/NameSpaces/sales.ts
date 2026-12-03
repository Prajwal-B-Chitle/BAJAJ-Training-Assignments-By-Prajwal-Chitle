namespace Sales {

    export namespace ExternalSales {

        export function calculateProfit(
            sellingPrice: number,
            costPrice: number,
            gst: number
        ): string {

            let netSales = sellingPrice / (1 + gst / 100);

            let profit = netSales - costPrice;

            return `External Sales Net Profit: \u20B9${profit.toFixed(2)}`;
        }
    }

    export namespace InternalSales {

        export function calculateProfit(
            sellingPrice: number,
            costPrice: number
        ): string {

            let profit = sellingPrice - costPrice;

            return `Internal Sales Net Profit: \u20B9${profit.toFixed(2)}`;
        }
    }
}

console.log(Sales.ExternalSales.calculateProfit(10000, 8000, 18));

console.log(Sales.InternalSales.calculateProfit(10000, 8000));