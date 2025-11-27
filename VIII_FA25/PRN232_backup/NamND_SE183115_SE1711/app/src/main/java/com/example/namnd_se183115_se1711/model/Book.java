package com.example.namnd_se183115_se1711.model;

import com.google.gson.annotations.SerializedName;

public class Book {
    @SerializedName("Book_id")
    private String Book_id;
    @SerializedName("book_title")
    private String book_title;
    @SerializedName("publication_date")
    private String publication_date;
    @SerializedName("type")
    private String type;
    @SerializedName("Author_id")
    private String Author_id;

    public Book(String book_id, String book_title, String publication_date, String type, String author_id) {
        Book_id = book_id;
        this.book_title = book_title;
        this.publication_date = publication_date;
        this.type = type;
        Author_id = author_id;
    }

    public String getBook_id() {
        return Book_id;
    }

    public void setBook_id(String book_id) {
        Book_id = book_id;
    }

    public String getBook_title() {
        return book_title;
    }

    public void setBook_title(String book_title) {
        this.book_title = book_title;
    }

    public String getPublication_date() {
        return publication_date;
    }

    public void setPublication_date(String publication_date) {
        this.publication_date = publication_date;
    }

    public String getType() {
        return type;
    }

    public void setType(String type) {
        this.type = type;
    }

    public String getAuthor_id() {
        return Author_id;
    }

    public void setAuthor_id(String author_id) {
        Author_id = author_id;
    }
}
