"use strict";
var FoodMenu;
(function (FoodMenu) {
    FoodMenu[FoodMenu["INDIAN"] = 1] = "INDIAN";
    FoodMenu[FoodMenu["ITALIAN"] = 2] = "ITALIAN";
    FoodMenu[FoodMenu["AMERICAN"] = 3] = "AMERICAN";
    FoodMenu[FoodMenu["JAPANESE"] = 4] = "JAPANESE";
})(FoodMenu || (FoodMenu = {}));
let CustomerFoodChoice = FoodMenu.INDIAN;
switch (+CustomerFoodChoice) {
    case 1:
        console.log('Customer made Indian Food Choice !');
        break;
    case 2:
        console.log('Customer made Italian Food Choice !');
        break;
    case 3:
        console.log('Customer made American Food Choice !');
        break;
    case 4:
        console.log('Customer made Japanese Food Choice !');
        break;
    default:
        console.log('we dont serve this food !');
        break;
}
//# sourceMappingURL=menu-enum.js.map