"use strict";
var __createBinding = (this && this.__createBinding) || (Object.create ? (function(o, m, k, k2) {
    if (k2 === undefined) k2 = k;
    var desc = Object.getOwnPropertyDescriptor(m, k);
    if (!desc || ("get" in desc ? !m.__esModule : desc.writable || desc.configurable)) {
      desc = { enumerable: true, get: function() { return m[k]; } };
    }
    Object.defineProperty(o, k2, desc);
}) : (function(o, m, k, k2) {
    if (k2 === undefined) k2 = k;
    o[k2] = m[k];
}));
var __setModuleDefault = (this && this.__setModuleDefault) || (Object.create ? (function(o, v) {
    Object.defineProperty(o, "default", { enumerable: true, value: v });
}) : function(o, v) {
    o["default"] = v;
});
var __importStar = (this && this.__importStar) || (function () {
    var ownKeys = function(o) {
        ownKeys = Object.getOwnPropertyNames || function (o) {
            var ar = [];
            for (var k in o) if (Object.prototype.hasOwnProperty.call(o, k)) ar[ar.length] = k;
            return ar;
        };
        return ownKeys(o);
    };
    return function (mod) {
        if (mod && mod.__esModule) return mod;
        var result = {};
        if (mod != null) for (var k = ownKeys(mod), i = 0; i < k.length; i++) if (k[i] !== "default") __createBinding(result, mod, k[i]);
        __setModuleDefault(result, mod);
        return result;
    };
})();
var __importDefault = (this && this.__importDefault) || function (mod) {
    return (mod && mod.__esModule) ? mod : { "default": mod };
};
Object.defineProperty(exports, "__esModule", { value: true });
console.log("Main Module Started!");
const advance_math_1 = require("./app/advance-math");
const basic_math_1 = __importStar(require("./app/basic-math"));
const customer_1 = __importDefault(require("./app/customer"));
console.log((0, basic_math_1.default)());
console.log(`Addition - ${(0, basic_math_1.addition)(100, 200)}`);
console.log(`subtraction - ${(0, basic_math_1.subtraction)(500, 200)}`);
console.log(`multiplication - ${(0, basic_math_1.multiplication)(10, 450)}`);
console.log(`division - ${(0, basic_math_1.division)(1000, 200)}`);
console.log(`square from main - ${(0, advance_math_1.square)(67)}`);
const c1 = new customer_1.default("Prajwal", "Chitle", "Pune");
console.log(c1.getPersonInfo());
const c2 = new customer_1.default("Alisha", "B.", "Pune");
console.log(c2.getPersonInfo());
console.log("Main Module is Ended!");
//# sourceMappingURL=main.js.map