import React, { useEffect, useState } from "react";

const API_BASE = "http://localhost:5000";

function App() {
    const [links, setLinks] = useState([]);
    const [id, setId] = useState("");
    const [url, setUrl] = useState("");
    const [error, setError] = useState("");

    async function loadLinks() {
        try {
            const res = await fetch(`${API_BASE}/api/links`);
            const data = await res.json();
            setLinks(data);
        } catch (e) {
            setError("Ошибка загрузки");
        }
    }

    useEffect(() => {
        loadLinks();
    }, []);

    async function createLink() {
        setError("");

        if (!id || !url) {
            setError("Заполни Id и URL");
            return;
        }

        try {
            const res = await fetch(`${API_BASE}/api/links`, {
                method: "POST",
                headers: { "Content-Type": "application/json" },
                body: JSON.stringify({
                    id: Number(id),
                    originalUrl: url
                })
            });

            if (!res.ok) {
                const text = await res.text();
                throw new Error(text);
            }

            setId("");
            setUrl("");
            loadLinks();
        } catch (e) {
            setError(e.message);
        }
    }

    async function deleteLink(linkId) {
        if (!window.confirm("Удалить запись?")) return;

        try {
            await fetch(`${API_BASE}/api/links/${linkId}`, {
                method: "DELETE"
            });
            loadLinks();
        } catch {
            setError("Ошибка удаления");
        }
    }

    return (
        <div style={{ padding: 20 }}>
            <h1>URL Shortener</h1>

            {error && <p style={{ color: "red" }}>{error}</p>}

            <div style={{ marginBottom: 20 }}>
                <input
                    placeholder="Id"
                    value={id}
                    onChange={(e) => setId(e.target.value)}
                />
                <input
                    placeholder="Original URL"
                    value={url}
                    onChange={(e) => setUrl(e.target.value)}
                    style={{ marginLeft: 10 }}
                />
                <button onClick={createLink} style={{ marginLeft: 10 }}>
                    Добавить
                </button>
            </div>

            <table border="1" cellPadding="10">
                <thead>
                    <tr>
                        <th>Id</th>
                        <th>OriginalUrl</th>
                        <th>ShortCode</th>
                        <th>Clicks</th>
                        <th>Удалить</th>
                    </tr>
                </thead>
                <tbody>
                    {links.map((link) => (
                        <tr key={link.id}>
                            <td>{link.id}</td>
                            <td>{link.originalUrl}</td>
                            <td>
                                {link.shortCode && (
                                    <a
                                        href={`${API_BASE}/${link.shortCode}`}
                                        target="_blank"
                                        rel="noreferrer"
                                    >
                                        {link.shortCode}
                                    </a>
                                )}
                            </td>
                            <td>{link.clicks}</td>
                            <td>
                                <button onClick={() => deleteLink(link.id)}>
                                    Удалить
                                </button>
                            </td>
                        </tr>
                    ))}
                </tbody>
            </table>
        </div>
    );
}

export default App;