import { Link } from 'react-router-dom'

const Album = (props) => {
    console.log(props.isIndividual, props.userId)
 

  return (
     <Link to={props.isIndividual ? `/${props.userId}/albums/${props.id}/images` : `/albums/${props.id}/images`} className='album'>
            <h4>{props.name}</h4>
            {props.cover === null ? (
               <img src="https://cdn.pixabay.com/photo/2018/11/03/15/51/here-3792307_1280.png" />
            ) : (
               <img src={props.cover}/>
            )}
    </Link>
  )
}

export default Album