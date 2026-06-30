async function testAuth() {
    const res = await ApiClient.get("/api/auth/debug");
    console.log("AUTH DEBUG:", res);
}