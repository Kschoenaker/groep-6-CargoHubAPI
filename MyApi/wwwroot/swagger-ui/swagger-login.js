
window.addEventListener("load", () => {
    const waitForSwagger = setInterval(() => {
        if (!window.ui || !document.querySelector(".swagger-ui")) {
            return;
        }

        clearInterval(waitForSwagger);

        const swagger = document.querySelector(".swagger-ui");

        const loginPanel = document.createElement("div");
        loginPanel.style.cssText =
            "padding:20px;margin:20px auto;max-width:500px;" +
            "border:1px solid #ccc;border-radius:8px;";

        loginPanel.innerHTML = `
            <h2>CargoHubAPI Login</h2>

            <form id="swagger-login-form">
                <label>Gebruikersnaam</label>
                <input id="swagger-username"
                       type="text"
                       required
                       style="display:block;width:100%;margin:8px 0 16px;padding:8px;">

                <label>Wachtwoord</label>
                <input id="swagger-password"
                       type="password"
                       required
                       style="display:block;width:100%;margin:8px 0 16px;padding:8px;">

                <button type="submit" class="btn authorize">
                    Inloggen
                </button>

                <p id="swagger-login-status"></p>
            </form>
        `;

        swagger.prepend(loginPanel);

        const form = document.getElementById("swagger-login-form");
        const status = document.getElementById("swagger-login-status");

        form.addEventListener("submit", async (event) => {
            event.preventDefault();

            const username = document.getElementById("swagger-username").value;
            const password = document.getElementById("swagger-password").value;

            status.textContent = "Bezig met inloggen...";

            try {
                const response = await fetch("/api/v2/auth/login", {
                    method: "POST",
                    headers: {
                        "Content-Type": "application/json"
                    },
                    body: JSON.stringify({
                        username: username,
                        password: password
                    })
                });

                const data = await response.json();

                if (!response.ok) {
                    throw new Error(
                        data.message || "Inloggen mislukt."
                    );
                }

                window.ui.preauthorizeApiKey("Bearer", data.token);

                document.getElementById("swagger-password").value = "";

                status.textContent =
                    `Succesvol ingelogd als ${data.username} (${data.role})!`;
            } catch (error) {
                status.textContent = error.message;
            }
        });
    }, 100);
});
