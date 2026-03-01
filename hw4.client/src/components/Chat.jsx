import { useState, useEffect } from 'react';

export default function Chat({ onLogout, isGuest }) {
    const [messages, setMessages] = useState([]);
    const [text, setText] = useState('');

    const loadMessages = () =>
        fetch('/api/messages')
            .then(r => r.json())
            .then(setMessages);

    useEffect(() => { loadMessages(); }, []);

    const handleSubmit = async (e) => {
        e.preventDefault();
        await fetch('/api/messages', {
            method: 'POST',
            headers: { 'Content-Type': 'application/json' },
            body: JSON.stringify(text)
        });
        setText('');
        loadMessages();
    };

    const handleLogout = async () => {
        await fetch('/api/account/logout', { method: 'POST' });
        onLogout();
    };

    return (
        <div>
            {!isGuest ? (
                <form onSubmit={handleSubmit}>
                    <textarea value={text} onChange={e => setText(e.target.value)} rows={4} cols={50} /><br />
                    <button type="submit">Add message</button>
                    <button type="button" onClick={handleLogout}>Logout</button>
                </form>
            ) : (
                <div>
                    <p>You are browsing as a guest</p>
                    <button onClick={handleLogout}>Login</button>
                </div>
            )}
            <div>
                {messages.map(msg => (
                    <div key={msg.id} style={{ border: '1px solid #ccc', margin: '8px', padding: '8px' }}>
                        <b>{msg.userLogin}</b> — {new Date(msg.dateTime).toLocaleString()}
                        <p>{msg.text}</p>
                    </div>
                ))}
            </div>
        </div>
    );
}