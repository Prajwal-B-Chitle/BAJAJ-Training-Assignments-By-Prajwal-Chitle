const ProductsInventory = [
        {
            productId : 2782,
            productName : "Samsung Galaxy ",
            unitPrice : 22000,
            quantity : 25,
            companyname : "Samsung"
        },
        {
            productId : 2783,
            productName : "Samsung Note ",
            unitPrice : 122000,
            quantity : 43,
            companyname : "Samsung"
        },
        {
            productId : 2784,
            productName : "Apple iPhone 15",
            unitPrice : 62000,
            quantity : 67,
            companyname : "Apple"
        },
        {
            productId : 2785,
            productName : "Apple iPhone 15 ",
            unitPrice : 112000,
            quantity : 56,
            companyname : "Apple"
        },
        {
            productId : 2786,
            productName : "Nokia 7 ",
            unitPrice : 32000,
            quantity : 77,
            companyname : "Nokia"
        }
       
];

new Date()

function searchProducts(stock : number ) : string [];

function searchProducts(companyname : string ) : string [];

function searchProducts(parameterName : number | string):string[]{

    const products = [...ProductsInventory];
    const foundProducts : string[] =[];
    if(typeof(parameterName) === 'number'){
        for(const product of products){
            if(product.quantity >= parameterName){
                foundProducts.push(product.productName);
            }
        }
    }
    else{
        for(const product of products){
            if(product.companyname === parameterName){
                foundProducts.push(product.productName);
            }
        }
    }
    return foundProducts;

}


console.log(searchProducts(50));
console.log(searchProducts('Samsung'));
