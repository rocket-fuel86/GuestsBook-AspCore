import { useState, useEffect } from 'react';
import Login from './components/Login';
import Register from './components/Register';
import Chat from './components/Chat';

export default function App() {
    const [page, setPage] = useState('login');
    const [isGuest, setIsGuest] = useState(false);

    useEffect(() => {
        fetch('/api/account/me')
            .then(r => r.json())
            .then(data => { if (data.isAuth) setPage('chat'); });
    }, []);

    if (page === 'chat') return <Chat isGuest={isGuest} onLogout={() => { setIsGuest(false); setPage('login'); }} />;
    if (page === 'register') return <Register onSuccess={() => { setIsGuest(false); setPage('chat'); }} onLogin={() => setPage('login')} />;
    return <Login onSuccess={(guest) => { setIsGuest(guest); setPage('chat'); }} onRegister={() => setPage('register')} />;
}