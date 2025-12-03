import axiosClient from "./axiosClient";

const albumApi = {
  getAll: () => axiosClient.get("/albums"),
  getById: (id) => axiosClient.get(`/albums/${id}`),
  getByUserId: (userId) => axiosClient.get(`/albums/userId/${userId}`),
  create: (userId, data) => axiosClient.post(`/albums/${userId}`, data),
  update: (id, data, userId) => axiosClient.put(`/albums/${userId}/${id}`, data),
  delete: (id, userId) => axiosClient.delete(`/albums/${userId}/${id}`)
};

export default albumApi;