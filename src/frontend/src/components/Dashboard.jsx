import { useEffect, useState } from 'react';
import { getCities, getWeather } from '../api';

function Dashboard({ token, username, onLogout }) {
  const [cities, setCities] = useState([]);
  const [selectedCity, setSelectedCity] = useState(null);
  const [weather, setWeather] = useState(null);
  const [citiesError, setCitiesError] = useState('');
  const [weatherError, setWeatherError] = useState('');
  const [loadingCities, setLoadingCities] = useState(true);
  const [loadingWeather, setLoadingWeather] = useState(false);

  useEffect(function loadCities() {
    async function fetchCities() {
      setLoadingCities(true);
      setCitiesError('');

      try {
        const data = await getCities(token);
        setCities(data);
      } catch (err) {
        setCitiesError(err.message || 'Failed to load cities');
      } finally {
        setLoadingCities(false);
      }
    }

    fetchCities();
  }, [token]);

  async function handleCitySelect(city) {
    setSelectedCity(city);
    setWeather(null);
    setWeatherError('');
    setLoadingWeather(true);

    try {
      const data = await getWeather(token, city.name);
      setWeather(data);
    } catch (err) {
      setWeatherError(err.message || 'Failed to load weather');
    } finally {
      setLoadingWeather(false);
    }
  }

  return (
    <div className="dashboard">
      <header className="dashboard-header">
        <div>
          <h1>Welcome, {username}</h1>
          <p>Your frequently used cities</p>
        </div>
        <button type="button" className="logout-btn" onClick={onLogout}>
          Log Out
        </button>
      </header>

      <div className="dashboard-content">
        <section className="cities-panel">
          <h2>Cities</h2>

          {loadingCities && <p className="loading">Loading cities...</p>}
          {citiesError && <p className="error">{citiesError}</p>}

          {!loadingCities && !citiesError && (
            <ul className="city-list">
              {cities.map(function renderCity(city) {
                const isSelected = selectedCity && selectedCity.name === city.name;

                return (
                  <li key={city.name}>
                    <button
                      type="button"
                      className={isSelected ? 'city-btn selected' : 'city-btn'}
                      onClick={function onClick() {
                        handleCitySelect(city);
                      }}
                    >
                      <span className="city-name">{city.name}</span>
                      <span className="city-country">{city.country}</span>
                    </button>
                  </li>
                );
              })}
            </ul>
          )}
        </section>

        <section className="weather-panel">
          <h2>Current Weather</h2>

          {!selectedCity && <p className="placeholder">Select a city to view weather</p>}
          {selectedCity && loadingWeather && <p className="loading">Loading weather for {selectedCity.name}...</p>}
          {selectedCity && weatherError && <p className="error">{weatherError}</p>}

          {selectedCity && weather && !loadingWeather && (
            <div className="weather-card">
              <div className="weather-header">
                <div>
                  <h3>{weather.city}</h3>
                  <p>{weather.country}</p>
                  <p className="local-time">Local time: {weather.localTime}</p>
                </div>
                {weather.conditionIcon && (
                  <img
                    src={weather.conditionIcon.startsWith('//') ? `https:${weather.conditionIcon}` : weather.conditionIcon}
                    alt={weather.condition}
                  />
                )}
              </div>

              <p className="temperature">{Math.round(weather.temperatureCelsius)}°C</p>
              <p className="condition">{weather.condition}</p>

              <div className="weather-details">
                <div>
                  <span>Feels like</span>
                  <strong>{Math.round(weather.feelsLikeCelsius)}°C</strong>
                </div>
                <div>
                  <span>Humidity</span>
                  <strong>{weather.humidity}%</strong>
                </div>
                <div>
                  <span>Wind</span>
                  <strong>{Math.round(weather.windKph)} km/h</strong>
                </div>
              </div>
            </div>
          )}
        </section>
      </div>
    </div>
  );
}

export default Dashboard;
