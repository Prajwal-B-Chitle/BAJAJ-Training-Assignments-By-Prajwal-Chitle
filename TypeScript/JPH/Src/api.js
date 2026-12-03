const baseUrl = "https://jsonplaceholder.typicode.com";
// Fetch all objects
export async function getAll(resource) {
    let response = await fetch(`${baseUrl}/${resource}`);
    if (!response.ok) {
        throw new Error("Failed to fetch data");
    }
    return await response.json();
}
// Fetch single object
export async function getById(resource, id) {
    let response = await fetch(`${baseUrl}/${resource}/${id}`);
    if (!response.ok) {
        throw new Error("Failed to fetch data");
    }
    return await response.json();
}
//# sourceMappingURL=api.js.map