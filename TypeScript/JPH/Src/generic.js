"use strict";
Object.defineProperty(exports, "__esModule", { value: true });
exports.getAll = getAll;
exports.getById = getById;
const baseUrl = "https://jsonplaceholder.typicode.com";
// Fetch all objects
async function getAll(resource) {
    let response = await fetch(`${baseUrl}/${resource}`);
    if (!response.ok) {
        throw new Error("Failed to fetch data");
    }
    return await response.json();
}
// Fetch single object
async function getById(resource, id) {
    let response = await fetch(`${baseUrl}/${resource}/${id}`);
    if (!response.ok) {
        throw new Error("Failed to fetch data");
    }
    return await response.json();
}
//# sourceMappingURL=generic.js.map