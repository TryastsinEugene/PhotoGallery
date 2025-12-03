import axios from 'axios';
import { useEffect, useState } from 'react';
import { useParams } from 'react-router-dom'

const Images = () => {
  const { id } = useParams();
  const [images, setImages] = useState([]);

  useEffect(() => {
    axios.get(`https://localhost:7072/api/albums/${id}/images`)
    .then(response => setImages(response.data))
  }, [])

  const imageElements = images.map((image, index) => (
    <div key={index}>
        <img src={image.photoUrl} />
    </div>
  ))
  return (
    <div className='images-container'>
        {imageElements}
    </div>
  )
}

export default Images