import { useState } from "react";

import authApi from "../../api/authApi";
import { jwtDecode } from "jwt-decode";
import { useUserStore } from "../../hooks/useUserStore";
import { useNavigate } from "react-router-dom";

const Login = () => {
  const [email, setEmail] = useState("");
  const [password, setPassword] = useState("");
   const navigate = useNavigate();
  const setUserId = useUserStore((s) => s.setUserId);

  const handleSubmit = async (e) => {
    e.preventDefault();
    const response = await authApi.login({
      Email: email,
      Password: password
    })

    const token = response.data.token;
    localStorage.setItem("token", token);

    const decoded = jwtDecode(token);
    
    const userId = decoded["http://schemas.xmlsoap.org/ws/2005/05/identity/claims/nameidentifier"]

    setUserId(userId)

    navigate('/');
  };

  return (
    <form onSubmit={handleSubmit} >
      <h2>Лог Ін</h2>
      <div>
        <label>Email:</label>
        <input
          type="email"
          value={email}
          onChange={(e) => setEmail(e.target.value)}
          required
          
        />
      </div>
      <div>
        <label>Пароль:</label>
        <input
          type="password"
          value={password}
          onChange={(e) => setPassword(e.target.value)}
          required
          
        />
      </div>
      <button type="submit">Зареєструватися</button>
    </form>
  );
}

export default Login