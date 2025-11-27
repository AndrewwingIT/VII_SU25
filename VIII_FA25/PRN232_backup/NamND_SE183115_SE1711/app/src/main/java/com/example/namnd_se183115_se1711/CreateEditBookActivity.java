package com.example.namnd_se183115_se1711;

import android.content.Intent;
import android.os.Bundle;
import android.widget.Button;
import android.widget.EditText;
import android.widget.Toast;

import androidx.activity.EdgeToEdge;
import androidx.appcompat.app.AppCompatActivity;

import com.example.namnd_se183115_se1711.di.NetworkModule;
import com.example.namnd_se183115_se1711.model.Book;
import com.example.namnd_se183115_se1711.remote.BookAPI;

import retrofit2.Call;
import retrofit2.Callback;
import retrofit2.Response;

public class CreateEditBookActivity extends AppCompatActivity {

    private EditText title, publication_date, type, author_id;
    private Button submit;

    @Override
    protected void onCreate(Bundle savedInstanceState) {
        super.onCreate(savedInstanceState);
        EdgeToEdge.enable(this);
        setContentView(R.layout.activity_create_edit_book);

        title = findViewById(R.id.title);
        publication_date = findViewById(R.id.publication_date);
        type = findViewById(R.id.type);
        author_id = findViewById(R.id.author_id);
        submit = findViewById(R.id.btnCreate);

        Button btnBack = findViewById(R.id.btnBack);
        btnBack.setOnClickListener(v -> finish());

        Intent intent = getIntent();
        String bookId = intent.getStringExtra("author_id");

        if (bookId != null) {
            submit.setText("Update");
            setFields(bookId);
        }

        submit.setOnClickListener(v -> createbook(bookId));
    }

    private void createbook(String bookId) {
        String titleText = title.getText().toString().trim();
        String publication_dateText = publication_date.getText().toString().trim();
        String typeText = type.getText().toString().trim();
        String author_idText = author_id.getText().toString().trim();

//        if (!validator(phoneText, author_idText, addressText, idMajorText, publication_dateText, typeText)) {
//            return;
//        }

        Book book = new Book(null, titleText, publication_dateText, typeText, author_idText);

        BookAPI bookAPI = NetworkModule.getBookAPI();
        Call<Book> call;

        if (bookId != null) {
            call = bookAPI.updateBook(Integer.parseInt(bookId), book);
        } else {
            call = bookAPI.addBook(book);
        }

        call.enqueue(new Callback<Book>() {
            @Override
            public void onResponse(Call<Book> call, Response<Book> response) {
                if (response.isSuccessful()) {
                    Toast.makeText(CreateEditBookActivity.this, "Success!", Toast.LENGTH_SHORT).show();
                    finish();
                } else {
                    Toast.makeText(CreateEditBookActivity.this, "Error: " + response.code(), Toast.LENGTH_SHORT).show();
                }
            }

            @Override
            public void onFailure(Call<Book> call, Throwable t) {
                Toast.makeText(CreateEditBookActivity.this, "Network error: " + t.getMessage(), Toast.LENGTH_SHORT).show();
            }
        });
    }

    private void setFields(String bookId) {
        BookAPI bookAPI = NetworkModule.getBookAPI();
        Call<Book> call = bookAPI.getBookById(bookId);

        call.enqueue(new Callback<Book>() {
            @Override
            public void onResponse(Call<Book> call, Response<Book> response) {
                if (response.isSuccessful()) {
                    Book book = response.body();
                    if (book != null) {
                        title.setText(book.getBook_title());
                        publication_date.setText(book.getPublication_date());
                        type.setText(book.getType());
                        author_id.setText(book.getAuthor_id());
                    }
                } else {
                    Toast.makeText(CreateEditBookActivity.this, "Error: " + response.code(), Toast.LENGTH_SHORT).show();
                }
            }

            @Override
            public void onFailure(Call<Book> call, Throwable t) {
                Toast.makeText(CreateEditBookActivity.this, "Network error: " + t.getMessage(), Toast.LENGTH_SHORT).show();
            }
        });
    }

    private boolean validator(String phoneText, String author_idText, String addressText, String idMajorText, String publication_dateText, String typeText) {
        if (phoneText.isEmpty() || author_idText.isEmpty() || addressText.isEmpty() || idMajorText.isEmpty() || publication_dateText.isEmpty() || typeText.isEmpty()) {
            Toast.makeText(this, "Please enter all the fields", Toast.LENGTH_SHORT).show();
            return false;
        }

        if (!author_idText.matches("[a-zA-Z0-9._-]+@[a-z]+\\.+[a-z]+")) {
            Toast.makeText(this, "Invalid author_id address", Toast.LENGTH_SHORT).show();
            return false;
        }

        if (!publication_dateText.matches("\\d{2}/\\d{2}/\\d{4}")) {
            Toast.makeText(this, "Invalid publication_date format (DD/MM/YYYY)", Toast.LENGTH_SHORT).show();
            return false;
        }

        if (!typeText.equalsIgnoreCase("male") && !typeText.equalsIgnoreCase("female")) {
            Toast.makeText(this, "Invalid type", Toast.LENGTH_SHORT).show();
            return false;
        }

        return true;
    }
}
