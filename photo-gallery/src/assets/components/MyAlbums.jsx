import { useState, useEffect } from 'react'
import Album from './Album';
import Header from './Header';

import { useUserStore } from "../../hooks/useUserStore";
import albumApi from '../../api/albumApi';

const MyAlbums = () => {
  const[albums, setAlbums] = useState([]);
  const[albumName, setAlbumName] = useState("");

  const { userId } = useUserStore();
 console.log(userId);
    
    useEffect(() => {
        const fetchData = async () => {
        try {
            const { data } = await albumApi.getByUserId(userId);
            setAlbums(data);
        } catch (e) {
            console.error(e);
        }
        };

        fetchData();
    }, []);

    const handleSubmit = async (e) => {
    e.preventDefault();
    const response = await albumApi.create(userId, {
      Name: albumName
    })

   // navigate('/');
  };


    const albumElements = albums.map((album) => (
       <Album id={album.id} name={album.name} cover={album.cover} key={album.id} isIndividual={true} userId={userId}/>
    ));

  return (
    <div className='wrapper'>
        <form onSubmit={handleSubmit} >
            <h2>Додати альбом</h2>
            <div>
                <label>Назва:</label>
                <input
                type="text"
                value={albumName}
                onChange={(e) => setAlbumName(e.target.value)}
                required
                />
            </div>
            <button type="submit">Додати</button>
        </form>
        <div className="album-grid">
            {albumElements}
         </div>
    </div>
  )
}

export default MyAlbums