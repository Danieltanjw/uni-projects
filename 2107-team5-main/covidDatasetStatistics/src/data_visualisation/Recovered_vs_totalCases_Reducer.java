/*
 * Done by: Reynard Lim
 */
package data_visualisation;

import java.io.IOException;
import java.util.ArrayList;
import java.util.Collections;
import java.util.List;
import org.apache.hadoop.io.DoubleWritable;
import org.apache.hadoop.io.IntWritable;
import org.apache.hadoop.io.Text;
import org.apache.hadoop.mapreduce.Reducer;

public class Recovered_vs_totalCases_Reducer extends Reducer<Text, Text, Text, Text> {
	private Text recovered_vs_totalcases_Text = new Text();
    @Override
    public void reduce(Text key, Iterable<Text> values, Reducer<Text, Text, Text, Text>.Context context) throws IOException, InterruptedException {
        for (Text value: values) {
        	recovered_vs_totalcases_Text.set(value);
        	System.out.println("Reducer = " + value);
        }
        context.write(key, recovered_vs_totalcases_Text);
    }
}