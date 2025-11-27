package com.example.namnd_se183115_se1711;

import android.content.Intent;
import android.os.Bundle;
import android.widget.Button;
import android.widget.EditText;
import android.widget.Toast;
import androidx.activity.EdgeToEdge;
import androidx.appcompat.app.AppCompatActivity;
import com.example.namnd_se183115_se1711.di.NetworkModule;
import com.example.namnd_se183115_se1711.model.Author;
import com.example.namnd_se183115_se1711.remote.AuthorAPI;
import retrofit2.Call;
import retrofit2.Callback;
import retrofit2.Response;

public class CreateEditAuthorActivity extends AppCompatActivity {

    private EditText name, email, phone, address;
    private Button submit;

    @Override
    protected void onCreate(Bundle savedInstanceState) {
        super.onCreate(savedInstanceState);
        EdgeToEdge.enable(this);
        setContentView(R.layout.activity_create_edit_author);

        name = findViewById(R.id.name);
        email = findViewById(R.id.email);
        phone = findViewById(R.id.phone);
        address = findViewById(R.id.address);
        submit = findViewById(R.id.btnCreate);

        Button btnBack = findViewById(R.id.btnBack);
        btnBack.setOnClickListener(v -> finish());

        Intent intent = getIntent();
        String authorId = intent.getStringExtra("author_id"); // unified key

        if (authorId != null) {
            submit.setText("Update");
            setFields(authorId);
        }

        submit.setOnClickListener(v -> createOrUpdate(authorId));
    }

    private void createOrUpdate(String authorId) {
        Author author = new Author(null,
                name.getText().toString().trim(),
                email.getText().toString().trim(),
                phone.getText().toString().trim(),
                address.getText().toString().trim());

        AuthorAPI api = NetworkModule.getAuthorAPI();
        Call<Author> call = (authorId != null)
                ? api.updateAuthor(authorId, author)
                : api.addAuthor(author);

        call.enqueue(new Callback<Author>() {
            @Override
            public void onResponse(Call<Author> call, Response<Author> response) {
                if (response.isSuccessful()) {
                    Toast.makeText(CreateEditAuthorActivity.this, "Success!", Toast.LENGTH_SHORT).show();
                    finish();
                } else {
                    Toast.makeText(CreateEditAuthorActivity.this, "Error: " + response.code(), Toast.LENGTH_SHORT).show();
                }
            }
            @Override
            public void onFailure(Call<Author> call, Throwable t) {
                Toast.makeText(CreateEditAuthorActivity.this, "Network error: " + t.getMessage(), Toast.LENGTH_SHORT).show();
            }
        });
    }

    private void setFields(String authorId) {
        NetworkModule.getAuthorAPI().getAuthorById(authorId)
                .enqueue(new Callback<Author>() {
                    @Override
                    public void onResponse(Call<Author> call, Response<Author> response) {
                        if (response.isSuccessful() && response.body() != null) {
                            Author a = response.body();
                            name.setText(a.getName());
                            email.setText(a.getEmail());
                            phone.setText(a.getPhone());
                            address.setText(a.getAddress());
                        } else {
                            Toast.makeText(CreateEditAuthorActivity.this, "Error: " + response.code(), Toast.LENGTH_SHORT).show();
                        }
                    }
                    @Override
                    public void onFailure(Call<Author> call, Throwable t) {
                        Toast.makeText(CreateEditAuthorActivity.this, "Network error: " + t.getMessage(), Toast.LENGTH_SHORT).show();
                    }
                });
    }
}
