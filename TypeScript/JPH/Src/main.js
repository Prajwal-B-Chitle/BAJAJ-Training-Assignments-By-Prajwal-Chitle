"use strict";
Object.defineProperty(exports, "__esModule", { value: true });
const users_js_1 = require("./users.js");
async function main() {
    console.log("JPH Application Started!");
    // Fetch User
    let user = await users_js_1.Users.loadUser(1);
    // Fetch related Posts
    await user.loadPosts();
    // Fetch related Todos
    await user.loadTodos();
    // Fetch Comments for each Post
    for (let post of user.posts) {
        await post.loadComments();
    }
    // Display complete data in JSON format
    console.log(JSON.stringify(user, null, 4));
    console.log("JPH Application Ended!");
}
main().catch(error => console.error(error));
//# sourceMappingURL=main.js.map