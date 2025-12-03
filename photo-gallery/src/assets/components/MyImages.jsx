import axios from 'axios';
import { useEffect, useState } from 'react';
import { useParams } from 'react-router-dom'
import imageApi from '../../api/imageApi';

const MyImages = () => {
  const { albumId } = useParams();
  const [images, setImages] = useState([]);
  const[imageName, setImageName] = useState("");

  useEffect(() => {
    axios.get(`https://localhost:7072/api/albums/${albumId}/images`)
    .then(response => setImages(response.data))
  }, [])

  const imageElements = images.map((image, index) => (
    <div key={index}>
        <img src={image.photoUrl} />
    </div>
  ))
  const handleSubmit = async (e) => {
    e.preventDefault();
    const response = await imageApi.create(albumId, {
      PhotoUrl: imageName
    })

   // navigate('/');
  };

  return (
    <>
    <form onSubmit={handleSubmit} >
            <h2>Додати Фото</h2>
            <div>
                <label>Додайте Url:</label>
                <input
                type="text"
                value={imageName}
                onChange={(e) => setImageName(e.target.value)}
                required
                />
            </div>
            <button type="submit">Додати</button>
        </form>
    <div className='images-container'>
        {imageElements}
    </div>
    </>
  )
}

export default MyImages