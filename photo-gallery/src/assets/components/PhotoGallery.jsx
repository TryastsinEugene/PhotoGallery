import { useState, useEffect } from 'react'
import Album from './Album';
import Header from './Header';

import { useUserStore } from "../../hooks/useUserStore";
import albumApi from '../../api/albumApi';

const PhotoGallery = () => {
    const[albums, setAlbums] = useState([]);
    const { userId } = useUserStore();

    useEffect(() => {
        const fetchData = async () => {
        try {
            const { data } = await albumApi.getAll();
            setAlbums(data);
        } catch (e) {
            console.error(e);
        }
        };

        fetchData();
    }, []);

    const albumElements = albums.map((album) => (
       <Album id={album.id} name={album.name} cover={album.cover} key={album.id} isIndividual={false}/>
    ));

  return (
    <div className='wrapper'>
        <Header userId={userId} />
        <div className="album-grid">
            {albumElements}
         </div>
    </div>
    
  )
}

export default PhotoGallery