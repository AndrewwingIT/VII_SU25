package com.example.namnd_se183115_se1711.remote;

import com.example.namnd_se183115_se1711.model.Book;

import java.util.List;

import retrofit2.Call;
import retrofit2.http.Body;
import retrofit2.http.DELETE;
import retrofit2.http.GET;
import retrofit2.http.POST;
import retrofit2.http.PUT;
import retrofit2.http.Path;

public interface BookAPI {

    @GET("Book")
    Call<List<Book>> getAllBook();

    @GET("Book/{BookId}")
    Call<Book> getBookById(@Path("BookId") String BookId);

    @POST("Book")
    Call<Book> addBook(
            @Body Book Book
    );

    @PUT("Book/{id}")
    Call<Book> updateBook(
            @Path("id") int id,
            @Body Book Book
    );

    @DELETE("Book/{id}")
    Call<Book> deleteBook(
            @Path("id") int id
    );

}
