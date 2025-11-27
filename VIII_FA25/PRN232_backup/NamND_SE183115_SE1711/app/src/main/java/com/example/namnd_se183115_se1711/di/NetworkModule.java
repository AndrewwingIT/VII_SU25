package com.example.namnd_se183115_se1711.di;

import com.example.namnd_se183115_se1711.remote.AuthorAPI;
import com.example.namnd_se183115_se1711.remote.BookAPI;

import retrofit2.Retrofit;
import retrofit2.converter.gson.GsonConverterFactory;

public class NetworkModule {
    private static String BASE_URL = "https://690d8417a6d92d83e851c54f.mockapi.io/";
    private static Retrofit retrofit = null;

    public static Retrofit getClient() {
        if (retrofit == null) {
            retrofit = new Retrofit.Builder()
                    .baseUrl(BASE_URL)
                    .addConverterFactory(GsonConverterFactory.create())
                    .build();
        }
        return retrofit;
    }

    public static AuthorAPI getAuthorAPI() {
        return getClient().create(AuthorAPI.class);
    }

    public static BookAPI getBookAPI() {
        return getClient().create(BookAPI.class);
    }
}
