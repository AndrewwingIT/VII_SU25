package com.example.namnd_se183115_se1711.adapter;

import android.content.Context;
import android.view.LayoutInflater;
import android.view.View;
import android.view.ViewGroup;
import android.widget.ArrayAdapter;
import android.widget.TextView;

import androidx.annotation.NonNull;
import androidx.annotation.Nullable;

import com.example.namnd_se183115_se1711.R;
import com.example.namnd_se183115_se1711.model.Book;

import java.util.ArrayList;

public class BookAdapter extends ArrayAdapter<Book> {

    public BookAdapter(@NonNull Context context, ArrayList<Book> list) {
        super(context, 0, list);
    }

    @NonNull
    @Override
    public View getView(int position, @Nullable View convertView, @NonNull ViewGroup parent) {

        if (convertView == null) {
            convertView = LayoutInflater.from(getContext()).inflate(R.layout.book_item, parent, false);
        }

        Book item = getItem(position);

        TextView tvBookId = convertView.findViewById(R.id.tvBookId);
        TextView tvBookTitle = convertView.findViewById(R.id.tvBookTitle);
        TextView tvDate = convertView.findViewById(R.id.tvDate);
        TextView tvType = convertView.findViewById(R.id.tvType);
        TextView tvAuthorId = convertView.findViewById(R.id.tvAuthorId);

        tvBookId.setText(item.getBook_id());
        tvBookTitle.setText(item.getBook_title());
        tvDate.setText(item.getPublication_date());
        tvType.setText(item.getType());
        tvAuthorId.setText(item.getAuthor_id());

        return convertView;
    }
}
