package com.example.namnd_se183115_se1711.remote;

import com.example.namnd_se183115_se1711.model.Author;
import java.util.List;
import retrofit2.Call;
import retrofit2.http.Body;
import retrofit2.http.DELETE;
import retrofit2.http.GET;
import retrofit2.http.POST;
import retrofit2.http.PUT;
import retrofit2.http.Path;

public interface AuthorAPI {

    @GET("Author")
    Call<List<Author>> getAllAuthor();

    @GET("Author/{AuthorId}")
    Call<Author> getAuthorById(@Path("AuthorId") String AuthorId);

    @POST("Author")
    Call<Author> addAuthor(@Body Author author);

    @PUT("Author/{id}")
    Call<Author> updateAuthor(@Path("id") String id, @Body Author author);

    @DELETE("Author/{id}")
    Call<Author> deleteAuthor(@Path("id") String id);
}
