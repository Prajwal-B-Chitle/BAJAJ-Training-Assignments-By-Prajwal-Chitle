interface Physics{
    physicsMethod():string;
}
interface Chemistry{
    chemistryMethod():string;
}
interface Biology{
    biologyMethod():string;
}


class Science implements Physics,Chemistry,Biology,ScienceDivision{

    biologyMethod(): string {
        throw new Error("Method not implemented.");
    }
    chemistryMethod(): string {
        throw new Error("Method not implemented.");
    }
    physicsMethod(): string {
        throw new Error("Method not implemented.");
    }

}

interface ScienceDivision extends Physics , Chemistry , Biology {

}

const physics :Physics = new Science();
const chemistry : Chemistry = new Science();
const biology : Biology = new Science();

const allDepts : ScienceDivision = new Science();


interface Product{
    productId:number ;
    productName : string;
    unitPrice : number;
    isBlacklist?: boolean;
}

class BaseProduct{

}

class BajajProduct implements Product{
    productId: number;
    productName: string;
    unitPrice: number;
    // isBlacklist: boolean;

}


function printProduct(product : Product):void{

}

const MyProduct:Product = {
    productId: 2392,
    productName: "Samsung Not",
    unitPrice: 120000
}