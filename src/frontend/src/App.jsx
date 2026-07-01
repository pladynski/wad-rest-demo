import { useState } from 'react';
import Login from './components/Login';
import Dashboard from './components/Dashboard';
import './App.css';

function App() {
  const [token, setToken] = useState(null);
  const [username, setUsername] = useState('');

  function handleLoginSuccess(newToken, newUsername) {
    setToken(newToken);
    setUsername(newUsername);
  }

  function handleLogout() {
    setToken(null);
    setUsername('');
  }

  return (
    <div className="app">
      {!token ? (
        <Login onLoginSuccess={handleLoginSuccess} />
      ) : (
        <Dashboard token={token} username={username} onLogout={handleLogout} />
      )}
    </div>
  );
}

export default App;
