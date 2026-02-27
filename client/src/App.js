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
            if (!res.ok) throw new Error("Не удалось загрузить список");
            const data = await res.json();
            setLinks(Array.isArray(data) ? data : []);
        } catch (e) {
            setError(e.message || "Ошибка загрузки");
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
            setError("OriginalUrl не должен быть пустым");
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
                throw new Error(text || "Не удалось создать ссылку");
            }

            setId("");
            setUrl("");
            await loadLinks();
        } catch (e) {
            setError(e.message || "Ошибка создания");
        }
    }

    async function deleteLink(linkId) {
        setError("");
        if (!window.confirm(`Удалить запись id=${linkId}?`)) return;

        try {
            const res = await fetch(`${API_BASE}/api/links/${linkId}`, { method: "DELETE" });
            if (!res.ok) {
                const text = await res.text();
                throw new Error(text || "Не удалось удалить");
            }
            await loadLinks();
        } catch (e) {
            setError(e.message || "Ошибка удаления");
        }
    }

    async function copyToClipboard(text) {
        try {
            await navigator.clipboard.writeText(text);
        } catch {
            // если нет прав — просто молча
        }
    }

    return (
        <div className="container">
            <div className="header">
                <div>
                    <h1 className="h1">URL Shortener</h1>
                    <p className="sub">Простой клиент для твоих эндпоинтов: GET/POST/DELETE /api/links</p>
                </div>

                <div className="badge">
                    <span>API:</span>
                    <span className="mono">{API_BASE}</span>
                </div>
            </div>

            <div className="card">
                <div className="row">
                    <div className="field" style={{ maxWidth: 220 }}>
                        <div className="label">Id</div>
                        <input className="input" placeholder="Например 1" value={id} onChange={(e) => setId(e.target.value)} />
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
                        <button className="btn btnPrimary" onClick={createLink}>Добавить</button>
                        <button className="btn btnGhost" onClick={loadLinks}>
                            {loading ? "Обновляю..." : "Обновить"}
                        </button>
                    </div>
                </div>

                {error && <div className="alert">{error}</div>}
                <div className="footerTip">
                    Подсказка: ShortCode генерируется на бэке. Клик по short-ссылке увеличит clicks.
                </div>
            </div>

            <div className="card">
                <div className="row" style={{ justifyContent: "space-between" }}>
                    <div>
                        <h2 style={{ margin: "0 0 6px" }}>Ссылки</h2>
                        <div className="smallMuted">Всего: {links.length}</div>
                    </div>
                    <div className="smallMuted">
                        Если swagger не открывается — проверь маршрут RedirectController (он не должен ловить /swagger).
                    </div>
                </div>

                <div style={{ height: 12 }} />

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
                                const shortUrl = l.shortCode ? `${shortBase}/${l.shortCode}` : "";
                                return (
                                    <tr key={l.id}>
                                        <td className="td mono">{l.id}</td>

                                        <td className="td tdUrl">
                                            <a href={l.originalUrl} target="_blank" rel="noreferrer">
                                                {l.originalUrl}
                                            </a>
                                        </td>

                                        <td className="td">
                                            {l.shortCode ? (
                                                <span className="pill pillGreen">
                                                    <a href={shortUrl} target="_blank" rel="noreferrer" className="mono">
                                                        {l.shortCode}
                                                    </a>
                                                    <button className="btn btnGhost" onClick={() => copyToClipboard(shortUrl)}>
                                                        Copy
                                                    </button>
                                                </span>
                                            ) : (
                                                <span className="smallMuted">—</span>
                                            )}
                                        </td>

                                        <td className="td">
                                            <span className="pill">
                                                <span className="mono">{l.clicks}</span>
                                            </span>
                                        </td>

                                        <td className="td">
                                            <div className="actions">
                                                <button className="btn btnDanger" onClick={() => deleteLink(l.id)}>Удалить</button>
                                            </div>
                                        </td>
                                    </tr>
                                );
                            })}

                            {links.length === 0 && (
                                <tr>
                                    <td className="td" colSpan="5">
                                        <span className="smallMuted">Пока нет записей. Добавь первую ссылку выше 👆</span>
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