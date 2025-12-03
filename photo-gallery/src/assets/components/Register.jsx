import { useState } from "react";
import axios from 'axios';

const Register = () => {
  const [email, setEmail] = useState("");
  const [password, setPassword] = useState("");
  const [firstName, setFirstName] = useState("");


  const handleSubmit = (e) => {
    e.preventDefault();
    axios.post("https://localhost:7072/api/authentication", {FirstName: firstName, Email: email, Password: password})
    .then(response => console.log(response))
    .catch(error => {
         if (error.response) {
            console.error("Server responded with:", error.response.data);
        } else {
            console.error("Error:", error.message);
        }
    })
  };

  return (
    <form onSubmit={handleSubmit} >
      <h2>Реєстрація</h2>
      <div>
        <label>Name:</label>
        <input
          type="text"
          value={firstName}
          onChange={(e) => setFirstName(e.target.value)}
          required
          
        />
      </div>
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


export default Register