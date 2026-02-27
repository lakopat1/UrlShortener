import React, { useEffect, useMemo, useState } from "react";
import "./App.css";

const API_BASE = "http://localhost:5000";

function App() {
    const [links, setLinks] = useState([]);
    const [id, setId] = useState("");
    const [url, setUrl] = useState("");
    const [error, setError] = useState("");
    const [loading, setLoading] = useState(false);

    const shortBase = useMemo(() => API_BASE, []);

    async function loadLinks() {
        setError("");
        setLoading(true);
        try {
            const res = await fetch(`${API_BASE}/api/links`);
            if (!res.ok) throw new Error("Ошибка загрузки");
            const data = await res.json();
            setLinks(Array.isArray(data) ? data : []);
        } catch (e) {
            setError(e.message || "Ошибка");
        } finally {
            setLoading(false);
        }
    }

    useEffect(() => {
        loadLinks();
    }, []);

    async function createLink() {
        setError("");

        const parsedId = Number(id);
        if (!Number.isInteger(parsedId) || parsedId <= 0) {
            setError("Id должен быть положительным числом");
            return;
        }

        if (!url.trim()) {
            setError("Введите URL");
            return;
        }

        try {
            const res = await fetch(`${API_BASE}/api/links`, {
                method: "POST",
                headers: { "Content-Type": "application/json" },
                body: JSON.stringify({ id: parsedId, originalUrl: url.trim() }),
            });

            if (!res.ok) {
                const text = await res.text();
                throw new Error(text || "Ошибка создания");
            }

            setId("");
            setUrl("");
            await loadLinks();
        } catch (e) {
            setError(e.message || "Ошибка");
        }
    }

    async function deleteLink(linkId) {
        setError("");
        if (!window.confirm(`Удалить запись id=${linkId}?`)) return;

        try {
            const res = await fetch(`${API_BASE}/api/links/${linkId}`, {
                method: "DELETE",
            });

            if (!res.ok) throw new Error("Ошибка удаления");

            await loadLinks();
        } catch (e) {
            setError(e.message || "Ошибка");
        }
    }

    async function copyToClipboard(text) {
        try {
            await navigator.clipboard.writeText(text);
        } catch { }
    }

    return (
        <div className="container">
            <div className="header">
                <h1 className="h1">URL Shortener</h1>
            </div>

            <div className="card">
                <div className="row">
                    <div className="field" style={{ maxWidth: 220 }}>
                        <div className="label">Id</div>
                        <input
                            className="input"
                            placeholder="1"
                            value={id}
                            onChange={(e) => setId(e.target.value)}
                        />
                    </div>

                    <div className="field">
                        <div className="label">OriginalUrl</div>
                        <input
                            className="input"
                            placeholder="https://example.com"
                            value={url}
                            onChange={(e) => setUrl(e.target.value)}
                        />
                    </div>

                    <div className="actions">
                        <button className="btn btnPrimary" onClick={createLink}>
                            Добавить
                        </button>
                        <button className="btn btnGhost" onClick={loadLinks}>
                            {loading ? "..." : "Обновить"}
                        </button>
                    </div>
                </div>

                {error && <div className="alert">{error}</div>}
            </div>

            <div className="card">
                <div className="tableWrap">
                    <table className="table">
                        <thead>
                            <tr>
                                <th className="th">Id</th>
                                <th className="th">OriginalUrl</th>
                                <th className="th">Short</th>
                                <th className="th">Clicks</th>
                                <th className="th">Actions</th>
                            </tr>
                        </thead>

                        <tbody>
                            {links.map((l) => {
                                const shortUrl = l.shortCode
                                    ? `${shortBase}/${l.shortCode}`
                                    : "";

                                return (
                                    <tr key={l.id}>
                                        <td className="td mono">{l.id}</td>

                                        <td className="td tdUrl">
                                            <a
                                                href={l.originalUrl}
                                                target="_blank"
                                                rel="noreferrer"
                                            >
                                                {l.originalUrl}
                                            </a>
                                        </td>

                                        <td className="td">
                                            {l.shortCode ? (
                                                <span className="pill pillGreen">
                                                    <a
                                                        href={shortUrl}
                                                        target="_blank"
                                                        rel="noreferrer"
                                                        className="mono"
                                                    >
                                                        {l.shortCode}
                                                    </a>
                                                    <button
                                                        className="btn btnGhost"
                                                        onClick={() => copyToClipboard(shortUrl)}
                                                    >
                                                        Copy
                                                    </button>
                                                </span>
                                            ) : (
                                                "—"
                                            )}
                                        </td>

                                        <td className="td">
                                            <span className="pill">
                                                <span className="mono">{l.clicks}</span>
                                            </span>
                                        </td>

                                        <td className="td">
                                            <button
                                                className="btn btnDanger"
                                                onClick={() => deleteLink(l.id)}
                                            >
                                                Удалить
                                            </button>
                                        </td>
                                    </tr>
                                );
                            })}

                            {links.length === 0 && (
                                <tr>
                                    <td className="td" colSpan="5">
                                        —
                                    </td>
                                </tr>
                            )}
                        </tbody>
                    </table>
                </div>
            </div>
        </div>
    );
}

export default App;