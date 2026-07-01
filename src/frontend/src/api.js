const USER_SERVICE_URL = 'http://localhost:5001';
const WEATHER_SERVICE_URL = 'http://localhost:5002';

export async function login(username, password) {
  const response = await fetch(`${USER_SERVICE_URL}/api/auth/login`, {
    method: 'POST',
    headers: {
      'Content-Type': 'application/json',
    },
    body: JSON.stringify({ username, password }),
  });

  if (!response.ok) {
    const message = await response.text();
    throw new Error(message || 'Login failed');
  }

  return response.json();
}

export async function getCities(token) {
  const response = await fetch(`${USER_SERVICE_URL}/api/cities`, {
    headers: {
      Authorization: `Bearer ${token}`,
    },
  });

  if (!response.ok) {
    throw new Error('Failed to load cities');
  }

  return response.json();
}

export async function getWeather(token, city) {
  const encodedCity = encodeURIComponent(city);
  const response = await fetch(`${WEATHER_SERVICE_URL}/api/weather?city=${encodedCity}`, {
    headers: {
      Authorization: `Bearer ${token}`,
    },
  });

  if (!response.ok) {
    const message = await response.text();
    throw new Error(message || 'Failed to load weather');
  }

  return response.json();
}
