import axiosClient from "./axiosClient";

const imageApi = {
  create: (albumId, data) => axiosClient.post(`/albums/${albumId}/images`, data),
};

export default imageApi;