import React from 'react'
import Button from './Button'
import { useUserStore } from '../../hooks/useUserStore';

const Header = (props) => {
  const clearUser = useUserStore((state) => state.clearUser);

  const logOut = () => {
      clearUser();  
      localStorage.setItem("token", "");
  }

  return (
    <div className='header-container'>
        <h1>Photo Gallery</h1>
        {!props.userId ? (
        <div className='buttons-wrapper'>
            <Button name={"Login"} link={'/login'} />
            <Button name={"Register"} link={'/register'} /> 
        </div>) : (
          <div className='buttons-wrapper'>
          <Button name={"My Account"} link={`/${props.userId}/albums`} />
          <button onClick={logOut}>Log Out</button>
          </div>
        )
        }
    </div>
  )
}

export default Header